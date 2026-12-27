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
        public Vector3 Target { get; private set; }
        public Vector3 Heading { get; private set; }
        public Vector3 DesiredVelocity { get; private set; }
        public float Balance => Phase == Phase.Down || Phase == Phase.KnockedOut ? 0 :
            Phase == Phase.Rising ? Strength : Mathf.Clamp01(1-instability/rules.knockdownThreshold);
        public string ActionId => move?.id ?? "";
        public bool Tired => Stamina < rules.fatigueThreshold*profile.stamina;
        internal float Hurt => 1 - Health/profile.health;
        internal bool Active => Phase == Phase.Active;
        internal bool Guard => Active && move.technique == Technique.Guard;
        internal MoveDefinition move;
        internal bool scored;
        float elapsed, delay, instability, recoverDuration, gait, brake;
        Vector3 stride, previousVelocity;

        public FighterState(FighterProfile source, FightRules rules, int side)
        {
            this.rules = rules;
            profile = source.Effective();
            Health = profile.health;
            Stamina = profile.stamina;
            Heading = side == 0 ? Vector3.right : Vector3.left;
            Target = -Heading*rules.startingGap*.5f;
        }

        public string Start(MoveDefinition action)
        {
            if (Phase == Phase.Down || Phase == Phase.Rising) return "Noch am Aufstehen";
            if (Phase == Phase.KnockedOut) return "K. o.";
            if (Phase == Phase.Holding || Phase == Phase.Held) return "Erst lösen";
            bool redirect = (action.technique == Technique.Stop || action.technique == Technique.Face) &&
                move != null && move.Movement && move.interruptible;
            if (Phase != Phase.Ready && !redirect) return "Noch in Bewegung";
            if ((action.allowed & StartState.Standing) == 0) return "Kein Griff";
            if (Stamina < action.cost) return "Außer Puste";
            Power = Tired && action.Offense ? rules.tiredPower : 1;
            Speed = profile.tempo * (Tired && (action.Offense || action.Movement) ? rules.tiredSpeed : 1);
            if (action.Movement) Speed *= Mathf.Lerp(.75f,1,Balance);
            Power *= action.technique == Technique.Kick ? profile.kick : profile.punch;
            if (action.cost > 0) Spend(action.cost);
            // A step follows the direction at command time, even while the torso turns.
            stride = Heading*action.target.x + Vector3.Cross(Heading,Vector3.up)*action.target.z;
            previousVelocity = DesiredVelocity;
            brake = redirect ? rules.brakingTime : 0;
            if (!redirect) gait = 0;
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
            move.Movement && DesiredVelocity.sqrMagnitude > .0001f ? gait :
            move.Offense && Phase == Phase.Windup ? Prepare : 0;

        internal float Strength => Phase switch
        {
            Phase.Down => .01f,
            Phase.KnockedOut => 0,
            Phase.Rising => Mathf.SmoothStep(.15f,1,elapsed*profile.balance/rules.standTime),
            Phase.Held => .70f,
            _ => Mathf.Clamp01(1-instability/rules.knockdownThreshold*.42f)
        };

        internal void MoveBy(Vector3 displacement)
        {
            float edge = rules.stanceLimit;
            Target = new Vector3(Mathf.Clamp(Target.x+displacement.x,-edge,edge),0,
                Mathf.Clamp(Target.z+displacement.z,-edge,edge));
        }

        // Integrate a trapezoidal speed profile. The distance is independent of the tick
        // boundary and tempo, including when acceleration and braking overlap.
        float Progress(float t)
        {
            float duration = move.active;
            float up = Mathf.Min(rules.accelerationTime,duration*.5f);
            float down = Mathf.Min(rules.brakingTime,duration*.5f);
            float area = duration - (up+down)*.5f;
            t = Mathf.Clamp(t,0,duration);
            if (t < up) return t*t/(2*up*area);
            float left = duration-t;
            return left < down ? 1-left*left/(2*down*area) : (t-up*.5f)/area;
        }

        void Steer(float dt, float delta, Vector3 toOpponent, Vector3 betweenTargets)
        {
            toOpponent.y = 0;
            if (Phase == Phase.Down || Phase == Phase.Rising || Phase == Phase.Holding || Phase == Phase.Held)
                return;
            // Commit the aim through windup and contact, so a sidestep can evade a strike.
            if (!(move?.Offense == true && Phase != Phase.Recovery) && toOpponent.sqrMagnitude > .0025f)
            {
                float rate = move?.technique == Technique.Face ? rules.faceRate : rules.turnRate;
                float yaw = Vector3.SignedAngle(Heading,toOpponent,Vector3.up);
                float turn = rate*dt*profile.tempo*Mathf.Lerp(.7f,1,Balance)*(Tired ? rules.tiredSpeed : 1);
                Heading = (Quaternion.AngleAxis(Mathf.Clamp(yaw,-turn,turn),Vector3.up)*Heading).normalized;
            }

            Vector3 travel = Vector3.zero;
            if (brake > 0)
            {
                brake = Mathf.Max(0,brake-dt);
                travel = previousVelocity*(dt*brake/rules.brakingTime);
            }
            else if (Phase == Phase.Windup && move.Offense && move.windup > 0)
                travel = Heading*(move.approach*Mathf.Min(delta,move.windup-elapsed)/move.windup);
            else if (Active && move.Movement)
            {
                float progress = Progress(elapsed+delta)-Progress(elapsed);
                if (move.technique == Technique.Step) travel = stride*progress;
                if (move.technique == Technique.Circle)
                {
                    // Describe a chord about the opponent. A tangent step alone spirals outwards.
                    float angle = move.target.z*progress/Mathf.Max(.01f,betweenTargets.magnitude);
                    travel = betweenTargets - Quaternion.AngleAxis(Mathf.Rad2Deg*angle,Vector3.up)*betweenTargets;
                }
            }
            Vector3 previous = Target;
            MoveBy(travel);
            DesiredVelocity = (Target-previous)/dt;
            gait = Mathf.Repeat(gait+(Target-previous).magnitude/rules.gaitLength,1);
        }

        // Both sides plan from the same tick. Share any blocked approach in proportion
        // to the inward component of each step, preserving lateral motion.
        internal static void Separate(FighterState a, FighterState b, Vector3 oldA, Vector3 oldB, float dt)
        {
            Vector3 separation = oldB-oldA;
            Vector3 axis = separation.normalized;
            float blocked = a.rules.minimumGap - Vector3.Dot(b.Target-a.Target,axis);
            if (blocked <= 0) return;
            float inA = Mathf.Max(0,Vector3.Dot(a.Target-oldA,axis));
            float inB = Mathf.Max(0,Vector3.Dot(oldB-b.Target,axis));
            float scale = Mathf.Min(1,blocked/Mathf.Max(.00001f,inA+inB));
            a.MoveBy(-axis*(scale*inA));
            b.MoveBy(axis*(scale*inB));
            a.DesiredVelocity = (a.Target-oldA)/dt;
            b.DesiredVelocity = (b.Target-oldB)/dt;
        }

        public bool Advance(float dt, Vector3 toOpponent, Vector3 betweenTargets)
        {
            if (Phase == Phase.KnockedOut || dt<=0) return false;
            delay = Mathf.Max(0,delay-dt);
            if (delay<=0 && Phase!=Phase.Holding)
                Stamina = Mathf.Min(profile.stamina,Stamina + profile.regeneration*dt);
            instability = Mathf.Max(0, instability-dt*profile.balance*6);
            float delta = dt * (Phase==Phase.Windup || Active || Phase==Phase.Recovery ? Speed : 1);
            Steer(dt,delta,toOpponent,betweenTargets);
            elapsed += delta;
            switch (Phase)
            {
                case Phase.Windup:
                    if (elapsed+.0001f >= move.windup) Enter(Phase.Active);
                    break;
                case Phase.Active:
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
            brake = 0;
            DesiredVelocity = Vector3.zero;
            if (!owner) move = null;
            Enter(owner ? Phase.Holding : Phase.Held);
        }

        internal void Recover()
        {
            recoverDuration = move?.recovery ?? .27f;
            Enter(Phase.Recovery);
        }

        internal void Damage(float damage, float push, Vector3 direction)
        {
            Health = Mathf.Max(0, Health-damage);
            instability += damage / profile.balance;
            MoveBy(direction*Mathf.Min(.23f,push*.005f));
        }

        internal bool LostBalance => instability >= rules.knockdownThreshold;
        internal void Fall()
        {
            brake = 0;
            DesiredVelocity = Vector3.zero;
            move=null;
            instability=0;
            Enter(Health<=0 ? Phase.KnockedOut : Phase.Down);
        }
    }
}
