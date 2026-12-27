using UnityEngine;

namespace SCF
{
    public enum Phase : byte { Ready, Windup, Active, Recovery, Holding, Held, Down, Rising, KnockedOut }

    // One instance per side, even when both choose the same fighter.
    public sealed class FighterState
    {
        public readonly FighterProfile profile;
        readonly FightRules rules;
        public float Health { get; private set; }
        public float Stamina { get; private set; }
        public Phase Phase { get; private set; }
        public float Power { get; private set; } = 1;
        public float Speed { get; private set; } = 1;
        public bool Tired => Stamina < rules.fatigueThreshold*profile.stamina;
        internal float Hurt => 1 - Health/profile.health;
        internal bool Active => Phase == Phase.Active;
        internal bool Guard => Active && move.technique == Technique.Guard;
        internal MoveDefinition move;
        internal bool scored;
        internal float x;
        float elapsed, delay, instability, recoverDuration;
        int direction;

        public FighterState(FighterProfile source, FightRules rules, int side)
        {
            this.rules = rules;
            profile = source.Effective();
            Health = profile.health;
            Stamina = profile.stamina;
            direction = side==0 ? 1 : -1;
            x = -direction*rules.startingGap*.5f;
        }

        public string Start(MoveDefinition action)
        {
            if (Phase == Phase.Down || Phase == Phase.Rising) return "Noch am Aufstehen";
            if (Phase == Phase.KnockedOut) return "K. o.";
            if (Phase == Phase.Holding || Phase == Phase.Held) return "Erst lösen";
            if (Phase != Phase.Ready) return "Noch in Bewegung";
            if ((action.allowed & StartState.Standing) == 0) return "Kein Griff";
            if (Stamina < action.cost) return "Außer Puste";
            Power = Tired && action.Offense ? rules.tiredPower : 1;
            Speed = profile.tempo * (Tired && action.Offense ? rules.tiredSpeed : 1);
            Power *= action.technique == Technique.Kick ? profile.kick : profile.punch;
            Spend(action.cost);
            move = action;
            scored = false;
            Enter(Phase.Windup);
            return null;
        }

        internal void Spend(float cost)
        {
            delay = rules.regenerationDelay;
            Stamina = Mathf.Max(0,Stamina-cost);
        }

        void Enter(Phase phase)
        {
            Phase = phase;
            elapsed = 0;
        }

        internal float Prepare => Phase switch
        {
            Phase.Windup => Mathf.Clamp01(elapsed/Mathf.Max(.01f,move.windup)),
            Phase.Active => 1-Extension,
            _ => 0
        };

        internal float Extension => Phase switch
        {
            Phase.Windup when move.technique == Technique.Guard => Prepare,
            Phase.Active => move.Offense ? Mathf.SmoothStep(0,1,elapsed/(.45f*move.active)) : 1,
            Phase.Recovery when move != null => 1 - Mathf.SmoothStep(0,1,elapsed/(.72f*recoverDuration)),
            Phase.Holding => 1,
            _ => 0
        };

        internal float Step => move == null ? 0 :
            move.technique == Technique.Step && Active ? elapsed/move.active :
            move.Offense && Phase == Phase.Windup ? Prepare : 0;

        internal float Strength => Phase switch
        {
            Phase.Down => .01f,
            Phase.KnockedOut => 0,
            Phase.Rising => Mathf.SmoothStep(.15f,1,elapsed*profile.balance/rules.standTime),
            Phase.Held => .70f,
            _ => Mathf.Clamp01(1-instability/rules.knockdownThreshold*.42f)
        };

        internal void MoveBy(float distance) => x = Mathf.Clamp(x+distance*direction,-3.49f,3.49f);

        public bool Advance(float dt, float gap)
        {
            if (Phase == Phase.KnockedOut) return false;
            delay = Mathf.Max(0,delay-dt);
            if (delay<=0 && Phase!=Phase.Holding)
                Stamina = Mathf.Min(profile.stamina,Stamina + profile.regeneration*dt);
            instability = Mathf.Max(0, instability-dt*profile.balance*6);
            float delta = dt * (Phase==Phase.Windup || Active || Phase==Phase.Recovery ? Speed : 1);
            elapsed += delta;
            switch (Phase)
            {
                case Phase.Windup:
                    if (move.Offense && move.windup > 0)
                        MoveBy(Mathf.Min(Mathf.Max(0,gap-1.17f),move.approach*Mathf.Min(delta,move.windup-elapsed+delta)/move.windup));
                    if (elapsed+.0001f >= move.windup) Enter(Phase.Active);
                    break;
                case Phase.Active:
                    if (move.technique == Technique.Step)
                    {
                        float travel = move.Reach*Mathf.Clamp(move.active-elapsed+delta,0,delta)/move.active;
                        MoveBy(travel < 0 ? travel : Mathf.Min(Mathf.Max(0,gap-1.17f),travel));
                    }
                    if (elapsed+.0001f >= move.active)
                    {
                        bool missed = move.Offense && !scored;
                        if (missed && move.technique==Technique.Kick) instability += Tired ? 26 : 9;
                        Recover();
                        return missed;
                    }
                    break;
                case Phase.Recovery:
                    if (elapsed+.0001f >= recoverDuration) { move=null; Enter(Phase.Ready); }
                    break;
                case Phase.Down:
                    if (elapsed >= rules.downTime) Enter(Phase.Rising);
                    break;
                case Phase.Rising:
                    if (elapsed*profile.balance >= rules.standTime) Enter(Phase.Ready);
                    break;
            }
            return false;
        }

        internal void Hold(bool owner)
        {
            if (!owner) move = null;
            Enter(owner ? Phase.Holding : Phase.Held);
        }

        internal void Recover()
        {
            recoverDuration = move?.recovery ?? .27f;
            Enter(Phase.Recovery);
        }

        internal void Damage(float damage, float push)
        {
            Health = Mathf.Max(0, Health-damage);
            instability += damage / profile.balance;
            MoveBy(-Mathf.Min(.23f,push*.005f));
        }

        internal bool LostBalance => instability >= rules.knockdownThreshold;
        internal void Fall()
        {
            move=null;
            instability=0;
            Enter(Health<=0 ? Phase.KnockedOut : Phase.Down);
        }
    }
}
