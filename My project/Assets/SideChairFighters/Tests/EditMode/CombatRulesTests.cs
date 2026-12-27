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

        [Test]
        public void ValidCatalogAndStableIds()
        {
            data.Validate();
            Assert.That(data.MoveIds.Count(),Is.EqualTo(8));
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
            for (int i=0;i<39;i++) a.Advance(.02f,1.3f);
            Assert.That(a.Stamina, Is.EqualTo(88));
            for (int i=0;i<4;i++) a.Advance(.02f,1.3f);
            Assert.That(a.Stamina, Is.GreaterThan(88));
            for (int i=0;i<100;i++) a.Advance(.02f,1.3f);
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
            for (int i=0;i<32;i++) a.Advance(.02f,1.3f);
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
            for (int i=0;i<60;i++) { a.Advance(.02f,1.3f); b.Advance(.02f,1.3f); }
            Assert.That(a.profile.stamina-a.Stamina,Is.GreaterThan(b.profile.stamina-b.Stamina));
            data.bruno.punch = 1.5f;
            Assert.That(a.profile.punch,Is.EqualTo(1.28f));
            Assert.That(new FighterState(data.bruno,data.rules,0).profile.punch,Is.EqualTo(1.5f));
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
