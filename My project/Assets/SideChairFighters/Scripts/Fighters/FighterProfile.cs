using System;
using UnityEngine;

namespace SCF
{
    [Serializable]
    public struct FighterProfile
    {
        public string name;
        public float health, stamina, regeneration, punch, kick, grip, tempo, balance;
        [Range(-.2f,.2f)] public float strengthModifier;

        public FighterProfile(string name, float health, float stamina, float regeneration, float punch,
            float kick, float grip, float tempo, float balance)
        {
            this.name = name;
            this.health = health;
            this.stamina = stamina;
            this.regeneration = regeneration;
            this.punch = punch;
            this.kick = kick;
            this.grip = grip;
            this.tempo = tempo;
            this.balance = balance;
            strengthModifier = 0;
        }

        // Copy by value. Modifiers only affect the new round.
        public FighterProfile Effective()
        {
            var result = this;
            float factor = 1 + Mathf.Clamp(strengthModifier, -.2f, .2f);
            result.punch *= factor;
            result.kick *= factor;
            result.grip *= factor;
            result.strengthModifier = 0;
            return result;
        }

        internal bool Valid() => !string.IsNullOrWhiteSpace(name) &&
            health >= 1 && health <= 500 && stamina >= 1 && stamina <= 500 && regeneration > 0 && regeneration <= 100 &&
            punch > 0 && punch <= 3 && kick > 0 && kick <= 3 && grip > 0 && grip <= 3 &&
            tempo >= .5f && tempo <= 1.5f && balance >= .5f && balance <= 1.5f && !float.IsNaN(strengthModifier);
    }

    [Serializable]
    public sealed class FightRules
    {
        public float regenerationDelay = .8f;
        public float fatigueThreshold = .25f;
        public float tiredPower = .67f, tiredSpeed = .73f;
        public float blockReduction = .7f;
        public float maxHold = 1.2f, holdDrain = 13, holdForce = 145, maxStretch = .45f;
        public float knockdownThreshold = 24, downTime = .88f, standTime = 1.15f;
        public float startingGap = 1.36f;
        [Header("Locomotion (m, s, degrees)")]
        public float minimumGap = 1.17f, stanceLimit = 3.49f;
        public float turnRate = 180, faceRate = 390, guardHalfAngle = 65;
        public float accelerationTime = .08f, brakingTime = .10f, gaitLength = .56f;

        internal bool Valid() => regenerationDelay >= 0 && regenerationDelay <= 5 && fatigueThreshold > 0 &&
            fatigueThreshold < 1 && tiredPower > 0 && tiredPower <= 1 && tiredSpeed > 0 && tiredSpeed <= 1 &&
            blockReduction >= 0 && blockReduction <= 1 && maxHold > 0 && maxHold <= 4 && holdDrain > 0 && holdDrain <= 100 &&
            holdForce > 0 && holdForce <= 500 && maxStretch > 0 && maxStretch <= 1 && knockdownThreshold > 0 &&
            knockdownThreshold <= 500 && downTime >= .2f && downTime <= 5 && standTime >= .5f && standTime <= 5 &&
            startingGap >= 1.24f && startingGap <= 5 && minimumGap >= 1 && minimumGap <= startingGap &&
            stanceLimit >= 3 && stanceLimit <= 3.6f && turnRate >= 30 && turnRate <= 540 &&
            faceRate >= turnRate && faceRate <= 720 && guardHalfAngle >= 15 && guardHalfAngle <= 90 &&
            accelerationTime >= .02f && accelerationTime <= .3f && brakingTime >= .02f && brakingTime <= .3f &&
            gaitLength >= .3f && gaitLength <= 1;
    }
}
