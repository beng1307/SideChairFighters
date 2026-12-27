using System;
using UnityEngine;

namespace SCF
{
    public enum Technique { Punch, Kick, Grab, Release, Guard, Step }
    public enum Limb { RightHand, LeftHand, BothHands, RightFoot, LeftFoot, Feet, None }
    [Flags] public enum StartState { Standing = 1, Holding = 2, Held = 4 }

    [Serializable]
    public sealed class MoveDefinition
    {
        public string id;
        public Technique technique;
        public StartState allowed;
        public Limb limb;
        [Tooltip("Local target in metres. X faces the opponent. Y is height above the floor. Z is distance from centre.")]
        public Vector3 target;
        public float windup, active, recovery, cost, damage, impulse, approach;
        public bool interruptible = true;
        public float hookArc;
        public string impactCue = "hit";
        public float Reach => target.x;

        public MoveDefinition(string id, Technique technique, Limb limb, float cost, float damage, float impulse,
            float windup, float active, float recovery, float approach, Vector3 target, float hookArc = 0)
        {
            this.id = id;
            this.technique = technique;
            this.limb = limb;
            this.cost = cost;
            this.damage = damage;
            this.impulse = impulse;
            this.windup = windup;
            this.active = active;
            this.recovery = recovery;
            this.approach = approach;
            this.target = target;
            this.hookArc = hookArc;
            allowed = technique == Technique.Release ? StartState.Held | StartState.Holding : StartState.Standing;
            if (technique == Technique.Grab) impactCue = "grab";
            if (technique == Technique.Release) impactCue = "release";
            if (technique == Technique.Guard) impactCue = "block";
            if (technique == Technique.Step) impactCue = "";
        }

        public bool Offense => technique == Technique.Punch || technique == Technique.Kick || technique == Technique.Grab;

        internal bool Valid()
        {
            bool correct = technique switch
            {
                Technique.Punch => (limb == Limb.RightHand || limb == Limb.LeftHand) && impactCue == "hit",
                Technique.Kick => (limb == Limb.RightFoot || limb == Limb.LeftFoot) && impactCue == "hit",
                Technique.Grab => limb == Limb.BothHands && impactCue == "grab",
                Technique.Guard => limb == Limb.BothHands && impactCue == "block",
                Technique.Release => limb == Limb.None && cost == 0 && impactCue == "release",
                Technique.Step => limb == Limb.Feet,
                _ => false
            };
            return correct && allowed == (technique == Technique.Release ?
                    StartState.Holding | StartState.Held : StartState.Standing) &&
                windup >= 0 && windup <= 3 && active >= .04f && active <= 4 && recovery >= .04f && recovery <= 4 &&
                damage >= 0 && damage <= 200 && impulse >= 0 && impulse <= 60 && cost >= 0 && cost <= 150 &&
                approach >= 0 && approach <= .35f && hookArc >= 0 && hookArc <= .6f &&
                target.sqrMagnitude <= 9 && (!Offense || Reach > .1f && Reach <= 1.25f) &&
                (technique != Technique.Step || Mathf.Abs(Reach) <= 1);
        }
    }
}
