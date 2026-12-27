using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SCF.Tests
{
    public sealed class CombatRulesTests
    {
        FightCatalog data;
        MoveDefinition quick;
        [SetUp]
        public void Setup()
        {
            data = ScriptableObject.CreateInstance<FightCatalog>();
            quick = data.moves.First(m=>m.id=="punch.quick");
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(data);

        MoveDefinition Action(string id) => data.moves.Single(m=>m.id==id);

        static void Advance(FighterState fighter, int ticks)
        {
            for (int i=0;i<ticks;i++)
            {
                var axis = fighter.Heading*1.3f;
                fighter.Advance(.02f,axis,axis);
            }
        }

        [Test]
        public void ValidCatalogAndStableIds()
        {
            data.Validate();
            Assert.That(data.MoveIds.Count(),Is.EqualTo(17));
            Array.Reverse(data.moves);
            data.Validate();
            Assert.That(data.MoveIds,Does.Not.Contain("punch.jab_left"));
            Assert.Throws<ArgumentOutOfRangeException>(()=>data.Profile(-1));
            Assert.Throws<ArgumentOutOfRangeException>(()=>data.Profile(3));
        }

        [TestCase("collision")]
        [TestCase("id")]
        [TestCase("window")]
        [TestCase("limb")]
        [TestCase("power")]
        [TestCase("pose")]
        [TestCase("hold")]
        [TestCase("step")]
        [TestCase("orbit")]
        [TestCase("yaw")]
        [TestCase("traction")]
        [TestCase("braking")]
        [TestCase("edge")]
        public void InvalidDataRejected(string which)
        {
            switch(which)
            {
                case "collision": quick.id = "guard.high"; break;
                case "id": quick.id = "wrong id"; break;
                case "window": quick.active = 0; break;
                case "limb": quick.limb = Limb.RightFoot; break;
                case "power": data.toni.punch = float.NaN; break;
                case "pose": data.pose.damping = -1; break;
                case "hold": data.rules.maxHold = -1; break;
                case "step": Action("step.left").target = Vector3.up; break;
                case "orbit": Action("move.circle").target = Vector3.zero; break;
                case "yaw": data.rules.turnRate = 0; break;
                case "traction": data.pose.soleGrip = float.NaN; break;
                case "braking": data.rules.brakingTime = 0; break;
                case "edge": data.rules.stanceLimit = 5; break;
            }
            Assert.Throws<InvalidOperationException>(data.Validate);
        }

        [Test]
        public void IdenticalFightersHaveIndependentResources()
        {
            var a = new FighterState(data.toni,data.rules,0);
            var b = new FighterState(data.toni,data.rules,1);
            Assert.IsNull(a.Start(quick));
            Assert.IsNotNull(a.Start(quick));
            Assert.That(a.Stamina, Is.EqualTo(88));
            Assert.That(b.Stamina, Is.EqualTo(100));
            Assert.That(data.toni.stamina, Is.EqualTo(100));
            Advance(a,39);
            Assert.That(a.Stamina, Is.EqualTo(88));
            Advance(a,4);
            Assert.That(a.Stamina, Is.GreaterThan(88));
            Advance(a,100);
            Assert.That(a.Stamina, Is.EqualTo(100));
        }

        [Test]
        public void PreChargeFatigueAndRejection()
        {
            data.toni.stamina = 50;
            var a = new FighterState(data.toni,data.rules,0);
            quick.cost = 39;
            Assert.IsNull(a.Start(quick));
            Assert.That(a.Power,Is.EqualTo(1));
            Advance(a,32);
            Assert.IsTrue(a.Tired);
            Assert.IsNotNull(a.Start(quick));
            Assert.That(a.Stamina, Is.EqualTo(11));
            quick.cost = 9;
            Assert.IsNull(a.Start(quick));
            Assert.That(a.Power,Is.EqualTo(.67f).Within(.0001f));
            Assert.That(a.Speed,Is.EqualTo(.73f).Within(.0001f));
        }

        [Test]
        public void BrunoHitsHarderFloRecoversFaster()
        {
            var a = new FighterState(data.bruno,data.rules,0);
            var b = new FighterState(data.flo,data.rules,1);
            var hook = data.moves.First(m=>m.id=="punch.heavy");
            a.Start(hook);
            b.Start(hook);
            Assert.That(a.Power,Is.GreaterThan(b.Power));
            Advance(a,60);
            Advance(b,60);
            Assert.That(a.profile.stamina-a.Stamina,Is.GreaterThan(b.profile.stamina-b.Stamina));
            data.bruno.punch = 1.5f;
            Assert.That(a.profile.punch,Is.EqualTo(1.28f));
            Assert.That(new FighterState(data.bruno,data.rules,0).profile.punch,Is.EqualTo(1.5f));
        }

        [TestCase("step.in",1,0)]
        [TestCase("step.out",-1,0)]
        [TestCase("step.left",0,1)]
        [TestCase("step.right",0,-1)]
        [TestCase("step.in_left",1,1)]
        [TestCase("step.in_right",1,-1)]
        [TestCase("step.out_left",-1,1)]
        [TestCase("step.out_right",-1,-1)]
        public void StepsFollowFacingAndShareStrideLength(string id, int forward, int left)
        {
            for (int side=0;side<2;side++)
            {
                var f = new FighterState(data.Profile(side),data.rules,side);
                var start = f.Target;
                var direction = new Vector3(forward,0,left).normalized*(side==0 ? 1 : -1);
                Assert.IsNull(f.Start(Action(id)));
                Assert.AreEqual(id,f.ActionId);
                Assert.AreEqual(f.profile.stamina-4,f.Stamina);
                Advance(f,35);
                Assert.That(Vector3.Distance(start+direction*.56f,f.Target),Is.LessThan(.0001f));
                Assert.AreEqual(Vector3.zero,f.DesiredVelocity);
                Assert.AreEqual("",f.ActionId);
            }
        }

        [Test]
        public void StopBrakesWithoutRefundOrAttackCancellation()
        {
            var f = new FighterState(data.toni,data.rules,0);
            Assert.IsNull(f.Start(Action("move.circle")));
            Advance(f,4);
            float first = f.DesiredVelocity.magnitude;
            Advance(f,9);
            float cruising = f.DesiredVelocity.magnitude;
            Assert.That(first,Is.GreaterThan(0).And.LessThan(cruising));
            Assert.IsNull(f.Start(Action("move.stop")));
            Advance(f,1);
            Assert.That(f.DesiredVelocity.magnitude,Is.GreaterThan(0).And.LessThan(cruising));
            Advance(f,9);
            Assert.AreEqual(Vector3.zero,f.DesiredVelocity);
            Assert.AreEqual(88,f.Stamina);
            Assert.IsNull(f.Start(quick));
            Assert.IsNotNull(f.Start(Action("move.stop")));
            Assert.IsNotNull(f.Start(Action("move.face")));
            Assert.AreEqual("punch.quick",f.ActionId);
        }

        [Test]
        public void GradualReorientationKeepsHeightAndLocksStrike()
        {
            var f = new FighterState(data.toni,data.rules,0);
            var offset = new Vector3(0,2,-1);
            f.Advance(.02f,offset,offset);
            float turn = Vector3.Angle(Vector3.right,f.Heading);
            Assert.That(turn, Is.EqualTo(data.rules.turnRate*.02f).Within(.001f));
            Assert.IsNull(f.Start(Action("move.face")));
            for (int i=0;i<25;i++) f.Advance(.02f,offset,offset);
            Assert.That(Vector3.Dot(f.Heading,Vector3.back),Is.GreaterThan(.999f));
            Assert.AreEqual(0,f.Heading.y);
            Assert.IsNull(f.Start(quick));
            for (int i=0;i<15;i++) f.Advance(.02f,Vector3.left,Vector3.left);
            Assert.That(Vector3.Dot(f.Heading,Vector3.back),Is.GreaterThan(.999f));
            Assert.That(f.Target.z,Is.EqualTo(-.15f).Within(.0001f));
        }

        [TestCase(9,1.2f)]
        [TestCase(-9,.8f)]
        public void ModifierIsBounded(float mod,float factor)
        {
            data.toni.strengthModifier = mod;
            var f = data.toni.Effective();
            Assert.That(f.punch,Is.EqualTo(factor));
            Assert.That(f.grip,Is.EqualTo(factor));
            Assert.That(f.kick,Is.EqualTo(factor));
        }
    }
}
