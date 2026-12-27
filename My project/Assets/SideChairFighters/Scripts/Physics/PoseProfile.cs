using System;
using UnityEngine;

namespace SCF
{
    [Serializable]
    public sealed class PoseProfile
    {
        public float spring = 68f, damping = 5, maxTorque = 75;
        public float coreSpring = 350, limbSpring = 730, strikeSpring = 1150, maxAcceleration = 240;
        public float stanceWidth = .16f, gloveHeight = 1.53f, headBob = .033f, torsoLean = 8;
        internal bool Valid() => spring >= 1 && spring <= 300 && damping > 0 && damping <= 40 &&
            maxTorque > 0 && maxTorque <= 300 && coreSpring > 0 && coreSpring <= 1000 &&
            limbSpring > 0 && limbSpring <= 1200 && strikeSpring > 0 && strikeSpring <= 1350 &&
            maxAcceleration > 0 && maxAcceleration <= 350 && stanceWidth > .08f && stanceWidth <= .25f &&
            gloveHeight >= 1 && gloveHeight <= 1.85f && headBob >= 0 && headBob <= .10f &&
            torsoLean >= 0 && torsoLean <= 20;
    }

    public enum Bone
    {
        Pelvis, Torso, Head, UpperRight, ForeRight, HandRight, UpperLeft, ForeLeft, HandLeft,
        ThighRight, ShinRight, FootRight, ThighLeft, ShinLeft, FootLeft
    }

    // Computes world-space targets only. Collisions and joint limits decide the actual pose.
    sealed class Stance
    {
        public readonly Vector3[] point = new Vector3[15];
        public readonly Quaternion[] rotation = new Quaternion[15];
        public readonly Vector3[] anchor = new Vector3[15];

        public void Solve(PoseProfile pose, float x, int sign, float time, bool tired, float hurt,
            MoveDefinition move, float prepare, float extend, float step)
        {
            float wave = Mathf.Sin(time * (tired ? 9 : 5));
            float bob = wave * pose.headBob * (tired ? 1.6f : 1);
            float lean = pose.torsoLean * extend * (move?.Offense == true ? 1 : 0);
            float sway = Mathf.Sin(3.2f * time) * (2 + 5 * hurt);
            point[0] = new Vector3(0, .90f + bob * .48f, 0);
            rotation[0] = Quaternion.Euler(0,0,sway * .65f);
            rotation[1] = Quaternion.Euler(0,0,sway - lean);
            anchor[1] = point[0] + rotation[0] * Vector3.up * .15f;
            point[1] = anchor[1] + rotation[1] * Vector3.up * .27f;
            anchor[2] = point[1] + rotation[1] * Vector3.up * .32f;
            rotation[2] = Quaternion.Euler(0,0,sway * 1.7f + 4 * wave - lean * .4f);
            point[2] = anchor[2] + rotation[2] * Vector3.up * .315f;
            for (int i = 0; i < 2; i++)
            {
                int z = i * 2 - 1;
                Vector3 shoulder = point[1] + rotation[1] * new Vector3(.02f,.20f,z*.309f);
                Vector3 glove = new Vector3(.31f + z*.06f, pose.gloveHeight + z*.08f + bob - (tired ? .32f : 0), z*.34f);
                Vector3 hip = point[0] + rotation[0] * new Vector3(0,0,z*.14f);
                float walking = Mathf.Sin(Mathf.PI * Mathf.Clamp01(2 * step - i));
                Vector3 foot = new Vector3(-z*.135f, .10f + .115f*walking, z * pose.stanceWidth);
                if (move != null)
                {
                    var aim = move.target;
                    aim.z *= z;
                    if (move.limb == Limb.BothHands || move.limb == (i == 0 ? Limb.RightHand : Limb.LeftHand))
                    {
                        if (move.Offense)
                            glove += prepare * new Vector3(-.15f,-.04f, z * move.hookArc);
                        glove = Vector3.Lerp(glove, aim, extend);
                        glove.z += z * move.hookArc * Mathf.Sin(Mathf.PI*extend) * .5f;
                    }
                    if (move.limb == (i == 0 ? Limb.RightFoot : Limb.LeftFoot))
                    {
                        foot = Vector3.Lerp(foot, new Vector3(.26f,.56f,z*.18f), prepare);
                        foot = Vector3.Lerp(foot, aim, extend);
                    }
                }
                Chain(3 + 3*i, shoulder, glove, .45f, Vector3.down, Quaternion.identity);
                Chain(9 + 3*i, hip, foot, .43f, Vector3.right, Quaternion.identity);
            }
            Quaternion facing = sign == 1 ? Quaternion.identity : Quaternion.Euler(0,180,0);
            for (int n = 0; n < 15; n++)
            {
                point[n] = facing * point[n] + x * Vector3.right;
                rotation[n] = facing * rotation[n];
                anchor[n] = facing * anchor[n] + x * Vector3.right;
            }
        }

        void Chain(int first, Vector3 start, Vector3 tip, float length, Vector3 pole, Quaternion end)
        {
            Vector3 axis = Vector3.ClampMagnitude(tip - start, 1.999f*length);
            Vector3 bend = Vector3.ProjectOnPlane(pole, axis).normalized;
            Vector3 middle = start + .5f*axis + bend * Mathf.Sqrt(length * length - .25f*axis.sqrMagnitude);
            anchor[first] = start;
            anchor[first+1] = middle;
            anchor[first+2] = start + axis;
            for (int n = first; n <= first+1; n++)
            {
                point[n] = .5f * (anchor[n] + anchor[n+1]);
                Vector3 up = (anchor[n+1] - anchor[n]).normalized;
                rotation[n] = Quaternion.LookRotation(Vector3.ProjectOnPlane(Vector3.forward,up), up);
            }
            rotation[first+2] = end;
            point[first+2] = anchor[first+2];
        }
    }
}
