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
        public float footLift = .115f, footSwing = .09f, soleGrip = .83f;
        internal bool Valid() => spring >= 1 && spring <= 300 && damping > 0 && damping <= 40 &&
            maxTorque > 0 && maxTorque <= 300 && coreSpring > 0 && coreSpring <= 1000 &&
            limbSpring > 0 && limbSpring <= 1200 && strikeSpring > 0 && strikeSpring <= 1350 &&
            maxAcceleration > 0 && maxAcceleration <= 350 && stanceWidth > .08f && stanceWidth <= .25f &&
            gloveHeight >= 1 && gloveHeight <= 1.85f && headBob >= 0 && headBob <= .10f &&
            torsoLean >= 0 && torsoLean <= 20 && footLift >= .02f && footLift <= .22f &&
            footSwing >= 0 && footSwing <= .16f && soleGrip >= .1f && soleGrip <= 1;
    }

    public enum Bone
    {
        Pelvis, Torso, Head, UpperRight, ForeRight, HandRight, UpperLeft, ForeLeft, HandLeft,
        ThighRight, ShinRight, FootRight, ThighLeft, ShinLeft, FootLeft
    }

    // Physics dimensions are independent of mesh topology, colours and player-edited names.
    readonly struct BodyShape
    {
        public readonly float hip, shoulder, handDepth, handWidth, pelvisY, leg, armRadius, legRadius;
        public readonly bool slim;
        public BodyShape(int profile)
        {
            slim = profile == 1;
            hip = slim ? .18f : .304f;
            shoulder = slim ? .305f : profile == 0 ? .48f : .49f;
            handDepth = slim ? .35f : .55f;
            handWidth = slim ? .34f : .465f;
            pelvisY = slim ? .99f : .89f;
            leg = slim ? .47f : .43f;
            armRadius = slim ? .103f : .143f;
            legRadius = slim ? .11f : .15f;
        }
    }

    // Computes world-space targets only. Collisions and joint limits decide the actual pose.
    sealed class Stance
    {
        public readonly Vector3[] point = new Vector3[15];
        public readonly Quaternion[] rotation = new Quaternion[15];
        public readonly Vector3[] anchor = new Vector3[15];

        public void Solve(PoseProfile pose, float x, int sign, float time, bool tired, float hurt,
            MoveDefinition move, float prepare, float extend, float step, int profile = 2)
        {
            Solve(pose,new BodyShape(profile),Vector3.right*x,Vector3.right*sign,time,tired,hurt,
                move,prepare,extend,step,Vector3.zero);
        }

        public void Solve(PoseProfile pose, BodyShape shape, Vector3 origin, Vector3 heading, float time,
            bool tired, float hurt, MoveDefinition move, float prepare, float extend, float step, Vector3 velocity)
        {
            Quaternion facing = Quaternion.LookRotation(Vector3.Cross(heading,Vector3.up),Vector3.up);
            Vector3 travel = Quaternion.Inverse(facing)*velocity.normalized;
            float wave = Mathf.Sin(time * (tired ? 9 : 5));
            float bob = wave * pose.headBob * (tired ? 1.6f : 1);
            float lean = pose.torsoLean * extend * (move?.Offense == true ? 1 : 0);
            float sway = Mathf.Sin(3.2f * time) * (2 + 5 * hurt);
            point[0] = new Vector3(0, shape.pelvisY + bob * .48f, 0);
            rotation[0] = Quaternion.Euler(0,0,sway * .65f);
            rotation[1] = Quaternion.Euler(0,0,sway - lean);
            anchor[1] = point[0] + rotation[0] * Vector3.up * .15f;
            point[1] = anchor[1] + rotation[1] * Vector3.up * (shape.slim ? .29f : .27f);
            anchor[2] = point[1] + rotation[1] * Vector3.up * .32f;
            rotation[2] = Quaternion.Euler(0,0,sway * 1.7f + 4 * wave - lean * .4f);
            point[2] = anchor[2] + rotation[2] * Vector3.up * (shape.slim ? .406f : .30f);
            for (int i = 0; i < 2; i++)
            {
                int z = i * 2 - 1;
                Vector3 shoulder = point[1] + rotation[1] * new Vector3(.02f,.21f,z*shape.shoulder);
                float height = pose.gloveHeight + (shape.slim ? .12f : 0) - (tired ? .32f : 0);
                Vector3 glove = new Vector3(shape.handDepth + z*.06f,height + z*.08f + bob,z*shape.handWidth);
                Vector3 hip = point[0] + rotation[0] * new Vector3(0,0,z*shape.hip);
                float walking = Mathf.Sin(Mathf.PI * Mathf.Clamp01(2 * step - i));
                Vector3 foot = new Vector3(-z*.135f,.10f+pose.footLift*walking,z*shape.hip*pose.stanceWidth/.16f);
                foot += travel * (z*pose.footSwing*Mathf.Sin(2*Mathf.PI*step));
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
                // Flex the elbows outside the belly, especially on the rounder silhouettes.
                Vector3 elbowPole = new Vector3(0,-1,z*(shape.slim ? .2f : .52f));
                Chain(3 + 3*i, shoulder, glove, .45f, elbowPole, Quaternion.identity);
                Chain(9 + 3*i, hip, foot, shape.leg, new Vector3(1,0,z*.4f), Quaternion.identity);
            }
            for (int n = 0; n < 15; n++)
            {
                point[n] = facing * point[n] + origin;
                rotation[n] = facing * rotation[n];
                anchor[n] = facing * anchor[n] + origin;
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
