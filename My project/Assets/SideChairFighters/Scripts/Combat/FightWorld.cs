using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SCF
{
    public sealed class FightWorld : IDisposable
    {
        readonly bool host;
        readonly FightRules rules;
        readonly FighterRig[] rigs = new FighterRig[2];
        readonly FighterState[] fighters = new FighterState[2];
        readonly Dictionary<string,MoveDefinition> moves = new Dictionary<string,MoveDefinition>();
        float time, heldFor;
        int owner = -1;
        ConfigurableJoint grip;
        bool disposed;
        public int Winner { get; private set; } = -1;
        public event Action<string,int> Cue;

        public FightWorld(FightCatalog catalog, bool host, int leftProfile, int rightProfile)
        {
            this.host = host;
            rules = catalog.rules;
            foreach (var m in catalog.moves) moves.Add(m.id,m);
            for (int i=0;i<2;i++)
            {
                int profile = i==0 ? leftProfile : rightProfile;
                fighters[i] = new FighterState(catalog.Profile(profile),rules,i);
                rigs[i] = new FighterRig(catalog,profile,i,fighters[i],host);
            }
            if (host) rigs[0].SeparateArms(rigs[1]);
        }

        public Transform[] Bones(int side) => rigs[side].bones;
        public Vector3 Center(int side) => Bones(side)[1].position;
        public byte State(int side) => (byte)fighters[side].Phase;
        public FighterState Fighter(int side) => fighters[side];

        public string TryMove(int side, string move)
        {
            if (!host || Winner != -1 || disposed) return "Runde nicht aktiv";
            if (side < 0 || side > 1 || move == null || !moves.TryGetValue(move,out var action)) return "Unbekannte Aktion";
            if (action.technique != Technique.Release) return fighters[side].Start(action);
            if (owner == -1) return "Kein Griff";
            EndGrip();
            return null;
        }

        // Cosmetic only, for the two non-simulated menu models.
        public void Preview(float seconds)
        {
            if (host || disposed) return;
            rigs[0].Preview(seconds);
            rigs[1].Preview(.9f*seconds+.75f);
        }

        public void Tick()
        {
            if (!host || disposed) return;
            float dt = Time.fixedDeltaTime;
            time += dt;
            if (Winner < 0)
            {
                ResolveContacts();
                MaintainGrip(dt);
                Vector3 oldA = fighters[0].Target, oldB = fighters[1].Target;
                Vector3 delta = Center(1) - Center(0);
                if (fighters[0].Advance(dt,delta,oldB-oldA)) Cue?.Invoke("miss",0);
                if (fighters[1].Advance(dt,-delta,oldA-oldB)) Cue?.Invoke("miss",1);
                FighterState.Separate(fighters[0],fighters[1],oldA,oldB,dt);
                for (int i=0;i<2;i++)
                {
                    var f = fighters[i];
                    if (f.Health<=0 || f.LostBalance ||
                        (f.Phase!=Phase.Down && f.Phase!=Phase.Rising && rigs[i].bodies[0].position.y<.46f))
                    {
                        EndGrip();
                        f.Fall();
                        rigs[i].bodies[1].AddForce(-f.Heading*26,ForceMode.Impulse);
                        Cue?.Invoke(f.Health<=0 ? "ko" : "fall",i);
                    }
                }
                bool a = fighters[0].Health<=0, b = fighters[1].Health<=0;
                if (a || b) Winner = a && b ? 2 : a ? 1 : 0;
            }
            for (int i=0;i<2;i++) rigs[i].Drive(time);
        }

        void ResolveContacts()
        {
            bool g0 = IsGrab(0), g1 = IsGrab(1);
            if (g0 && g1)
            {
                for (int i=0;i<2;i++)
                {
                    Vector3 away = -fighters[i].Heading;
                    fighters[i].MoveBy(away*.19f);
                    fighters[i].Recover();
                    rigs[i].bodies[1].AddForce(away*24,ForceMode.Impulse);
                }
                Cue?.Invoke("release",0);
            }
            else
            {
                // Both strikes are settled before any interruption or knockout.
                for (int i=0;i<2;i++)
                    if (rigs[i].contact.HasValue && !IsGrab(i)) Strike(i,rigs[i].contact.Value);
                if (g0 || g1)
                {
                    int i = g0 ? 0 : 1;
                    var victim = fighters[1-i];
                    if (victim.Phase != Phase.Down && victim.Phase != Phase.Rising &&
                        (victim.move == null || victim.move.interruptible))
                        BeginGrip(i,rigs[i].contact.Value);
                }
            }
            rigs[0].contact=null;
            rigs[1].contact=null;
        }

        bool IsGrab(int i) => rigs[i].contact.HasValue && fighters[i].move?.technique == Technique.Grab;
        void Strike(int i, FighterRig.Contact contact)
        {
            var attacker = fighters[i];
            var victim = fighters[1-i];
            var move = attacker.move;
            Vector3 source = Vector3.ProjectOnPlane(Center(i)-Center(1-i),Vector3.up);
            Vector3 facing = Vector3.ProjectOnPlane(Bones(1-i)[1].right,Vector3.up);
            bool block = victim.Guard && move.technique == Technique.Punch &&
                Vector3.Dot(source.normalized,facing.normalized) >= Mathf.Cos(rules.guardHalfAngle*Mathf.Deg2Rad);
            float strength = attacker.Power*(block ? 1-rules.blockReduction : 1);
            float impulse = strength*move.impulse;
            attacker.scored = true;
            victim.Damage(strength*move.damage,impulse,attacker.Heading);
            var force = (attacker.Heading+Vector3.up*.17f)*impulse;
            rigs[1-i].bodies[contact.other.bone].AddForceAtPosition(force*.64f,contact.point,ForceMode.Impulse);
            rigs[1-i].bodies[1].AddForce(force*.36f,ForceMode.Impulse);
            Cue?.Invoke(block ? victim.move.impactCue : move.impactCue,1-i);
        }

        void BeginGrip(int i, FighterRig.Contact contact)
        {
            owner = i;
            heldFor = 0;
            var hand = rigs[i].bodies[contact.hand];
            var target = rigs[1-i].bodies[contact.other.bone];
            grip = hand.gameObject.AddComponent<ConfigurableJoint>();
            grip.autoConfigureConnectedAnchor = false;
            grip.connectedBody = target;
            grip.anchor = hand.transform.InverseTransformPoint(contact.point);
            grip.connectedAnchor = target.transform.InverseTransformPoint(contact.point);
            grip.xMotion = grip.yMotion = grip.zMotion = ConfigurableJointMotion.Free;
            grip.angularXMotion = grip.angularYMotion = grip.angularZMotion = ConfigurableJointMotion.Free;
            var drive = new JointDrive { positionSpring=870, positionDamper=57, maximumForce=rules.holdForce*fighters[i].profile.grip };
            grip.xDrive = grip.yDrive = grip.zDrive = drive;
            fighters[i].Hold(true);
            fighters[1-i].Hold(false);
            Cue?.Invoke("grab",1-i);
        }

        void MaintainGrip(float dt)
        {
            if (owner<0) return;
            var fighter = fighters[owner];
            heldFor += dt;
            fighter.Spend(dt*rules.holdDrain);
            if (!grip || !grip.connectedBody || fighter.Stamina<=0 || heldFor>=rules.maxHold ||
                Vector3.Distance(grip.transform.TransformPoint(grip.anchor),
                    grip.connectedBody.transform.TransformPoint(grip.connectedAnchor)) > rules.maxStretch)
                EndGrip();
        }

        void EndGrip()
        {
            if (owner<0) return;
            int side = owner;
            owner = -1;
            if (grip)
            {
                grip.xDrive = grip.yDrive = grip.zDrive = default;
                Object.Destroy(grip);
                grip = null;
            }
            fighters[side].Recover();
            fighters[1-side].Recover();
            Cue?.Invoke("release",1-side);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Cue = null;
            EndGrip();
            foreach (var rig in rigs) rig.Dispose();
        }
    }
}
