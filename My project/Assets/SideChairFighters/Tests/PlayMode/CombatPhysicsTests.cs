using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SCF.Tests
{
    // Run actual solver steps without binding wall-clock test duration to the display frame rate.
    public sealed class CombatPhysicsTests
    {
        SimulationMode previous;
        GameObject floor;
        FightCatalog data;
        FightWorld world;
        readonly List<string> events = new List<string>();
        string trace = "";

        [SetUp]
        public void Setup()
        {
            previous = Physics.simulationMode;
            Physics.simulationMode = SimulationMode.Script;
            floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.localScale = new Vector3(8,.2f,6);
            floor.transform.position = new Vector3(0,-.1f,0);
            data = ScriptableObject.CreateInstance<FightCatalog>();
            Physics.SyncTransforms();
            trace = "";
        }

        [TearDown]
        public void Cleanup()
        {
            world?.Dispose();
            floor.SetActive(false);
            Object.Destroy(floor);
            Object.Destroy(data);
            Physics.simulationMode = previous;
        }

        void Round(int left=2,int right=2)
        {
            world?.Dispose();
            events.Clear();
            world = new FightWorld(data,true,left,right);
            world.Cue += (cue,side) => events.Add(cue+side);
            Physics.SyncTransforms();
            Run(80);
        }

        void Run(int ticks, int traceSide=-1, int bone=5)
        {
            for (int t=0;t<ticks;t++)
            {
                world.Tick();
                Physics.Simulate(.02f);
                if (traceSide>=0 && t<40 && t%2==0)
                    trace += $" {t} {world.Fighter(traceSide).Phase} {world.Bones(traceSide)[bone].position} target {world.Center(1-traceSide)}\n";
            }
        }

        [Test]
        public void IdleForThirtySeconds()
        {
            Round();
            float y = world.Bones(0)[2].position.y, wobble=0;
            for (int i=0;i<150;i++)
            {
                Run(10);
                wobble = Mathf.Max(wobble,Mathf.Abs(y-world.Bones(0)[2].position.y));
                for (int p=0;p<2;p++)
                {
                    Assert.That(world.Bones(p)[0].position.y,Is.InRange(.72f,1.12f));
                    Assert.That(world.Bones(p)[11].position.y,Is.InRange(.065f,.16f));
                    Assert.That(world.State(p),Is.Zero);
                    Assert.That(world.Fighter(p).Health,Is.EqualTo(100));
                }
            }
            Assert.That(wobble,Is.GreaterThan(.003f));
            Assert.IsEmpty(events);
        }

        [TestCase(0,"punch.quick",5,8)]
        [TestCase(1,"punch.quick",5,8)]
        [TestCase(0,"punch.heavy",8,18)]
        [TestCase(1,"punch.heavy",8,18)]
        [TestCase(0,"kick.front",11,15)]
        [TestCase(1,"kick.front",11,15)]
        public void OneContactPerAttack(int side,string id,int bone,int damage)
        {
            Round();
            float x = world.Center(1-side).x;
            Assert.IsNull(world.TryMove(side,id));
            Run(65,side,bone);
            CollectionAssert.AreEqual(new[]{"hit"+(1-side)},events,trace);
            Assert.That(world.Fighter(1-side).Health, Is.EqualTo(100-damage).Within(.01f));
            Assert.That(Mathf.Abs(world.Center(1-side).x-x), Is.GreaterThan(.02f));
        }

        [TestCase(0,0)]
        [TestCase(1,1)]
        [TestCase(2,2)]
        public void QuickPunchHitsAcrossIdleCycle(int profile,int target)
        {
            for (int delay=0;delay<66;delay+=11)
            {
                Round(target,profile);
                Run(delay);
                Assert.IsNull(world.TryMove(1,"punch.quick"));
                Run(48,1);
                Assert.That(events,Does.Contain("hit0"),"start "+delay+trace);
                trace="";
            }
        }

        [Test]
        public void GuardAndMissAfterRetreat()
        {
            Round();
            Assert.IsNull(world.TryMove(0,"guard.high"));
            Assert.IsNull(world.TryMove(1,"punch.quick"));
            Run(75,1);
            Assert.That(world.Fighter(0).Health,Is.EqualTo(97.6f).Within(.01f),trace);
            Assert.That(events,Does.Contain("block0"));
            Assert.IsNull(world.TryMove(0,"step.out"));
            Run(35);
            Assert.IsNull(world.TryMove(1,"punch.quick"));
            Run(45);
            Assert.That(events,Does.Contain("miss1"));
            Assert.That(world.Fighter(0).Health,Is.EqualTo(97.6f).Within(.01f));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(-1)]
        public void GripCanEndFromEitherSideOrTimeout(int release)
        {
            Round();
            Assert.IsNull(world.TryMove(0,"grab.short"));
            Run(26,0);
            Assert.That(world.Fighter(0).Phase,Is.EqualTo(Phase.Holding),trace);
            Assert.That(world.Fighter(1).Phase,Is.EqualTo(Phase.Held));
            Assert.IsNotNull(world.TryMove(1,"kick.front"));
            if (release>=0) Assert.IsNull(world.TryMove(release,"grab.release"));
            Run(100);
            CollectionAssert.AreEqual(new[]{"grab1","release1"},events);
            Assert.That(world.State(0),Is.Zero);
            Assert.That(world.State(1),Is.Zero);
            Assert.That(world.Fighter(1).Health,Is.EqualTo(100));
        }

        [Test]
        public void NoGripAtDistanceAndNoDanglingGripAfterDispose()
        {
            data.rules.startingGap = 2.4f;
            Round();
            world.TryMove(1,"grab.short");
            Run(60);
            CollectionAssert.AreEqual(new[]{"miss1"},events);
            data.rules.startingGap = 1.36f;
            Round();
            world.TryMove(1,"grab.short");
            Run(26);
            Assert.That(world.Fighter(1).Phase,Is.EqualTo(Phase.Holding));
            world.Dispose();
            world.Dispose();
            Assert.IsFalse(world.Bones(1)[5].gameObject.activeInHierarchy);
            Round();
            Assert.That(world.State(0),Is.Zero);
        }

        [Test]
        public void ConcurrentGrabsRebound()
        {
            Round();
            world.TryMove(0,"grab.short");
            world.TryMove(1,"grab.short");
            Run(50,0);
            CollectionAssert.AreEqual(new[]{"release0"},events,trace);
            Assert.That(world.Center(1).x-world.Center(0).x,Is.GreaterThan(1.43f));
        }

        [Test]
        public void KnockdownAndStandUp()
        {
            data.rules.knockdownThreshold = 10;
            Round();
            world.TryMove(1,"punch.heavy");
            Run(50);
            Assert.That(events, Does.Contain("fall0"));
            Assert.That(world.Bones(0)[0].position.y,Is.LessThan(.68f));
            Assert.IsNotNull(world.TryMove(0,"punch.quick"));
            Run(160);
            Assert.That(world.Fighter(0).Phase,Is.EqualTo(Phase.Ready));
            Assert.That(world.Bones(0)[0].position.y,Is.GreaterThan(.76f));
        }

        [Test]
        public void DoubleKnockoutAndThreeCleanRematches()
        {
            data.toni.health = 8;
            for (int i=0;i<=3;i++)
            {
                Round();
                Assert.That(world.Winner,Is.EqualTo(-1));
                world.TryMove(0,"punch.quick");
                world.TryMove(1,"punch.quick");
                Run(35,0);
                Assert.That(world.Winner, Is.EqualTo(2),trace);
                Assert.That(events.Count(e=>e.StartsWith("ko")),Is.EqualTo(2));
            }
        }

        [Test]
        public void TwoHeadCollidersStillScoreOnce()
        {
            Round();
            var head = world.Bones(1)[2];
            var duplicate = head.gameObject.AddComponent<SphereCollider>();
            duplicate.radius = head.GetComponent<SphereCollider>().radius;
            foreach (var bone in world.Bones(1))
                if (bone != head) Physics.IgnoreCollision(duplicate,bone.GetComponent<Collider>());
            world.TryMove(0,"punch.heavy");
            Run(80,0,8);
            CollectionAssert.AreEqual(new[]{"hit1"},events,trace);
            Assert.That(world.Fighter(1).Health,Is.EqualTo(82));
        }

        [Test]
        public void AtRopeLimitAFailedStrikeIsStillAMiss()
        {
            var barrier = new GameObject("Rope stop");
            barrier.transform.SetParent(floor.transform,true);
            barrier.transform.position = new Vector3(4.2f,1.8f,0);
            barrier.AddComponent<BoxCollider>().size = new Vector3(.4f,4f,5f);
            Round();
            for(int i=0;i<6;i++) { world.TryMove(1,"step.out"); Run(35); }
            world.TryMove(1,"kick.front");
            Run(75);
            Assert.That(world.Center(1).x,Is.InRange(3.2f,3.8f));
            Assert.That(world.Fighter(0).Health,Is.EqualTo(100));
            Assert.That(world.Fighter(1).Health,Is.EqualTo(100));
            Assert.That(events,Does.Contain("miss1"));
        }

        [Test]
        public void HoldingConsumesStaminaAndExhaustionBreaksGrip()
        {
            data.toni.stamina=25;
            Round();
            world.TryMove(0,"grab.short");
            Run(36);
            Assert.That(world.Fighter(0).Phase, Is.EqualTo(Phase.Holding));
            Assert.That(world.Fighter(0).Stamina,Is.LessThan(7));
            Run(25);
            CollectionAssert.AreEqual(new[]{"grab1","release1"},events);
            Assert.That(world.Fighter(0).Stamina,Is.Zero);
            Assert.IsNotNull(world.TryMove(0,"punch.heavy"));
        }

        [Test]
        public void GripCanBeatGuardAndBreaksWhenOverstretched()
        {
            Round();
            world.TryMove(1,"guard.high");
            world.TryMove(0,"grab.short");
            Run(26);
            Assert.That(world.Fighter(0).Phase,Is.EqualTo(Phase.Holding));
            var attachment = world.Bones(0).SelectMany(b=>b.GetComponents<ConfigurableJoint>())
                .Single(j=>j.xMotion==ConfigurableJointMotion.Free);
            attachment.connectedAnchor += Vector3.right*1.5f;
            Run(1);
            Assert.That(attachment.xDrive.maximumForce,Is.Zero);
            CollectionAssert.AreEqual(new[]{"grab1","release1"},events);
        }

        [Test]
        public void FallingWhileHeldCleansUpGrip()
        {
            Round();
            world.TryMove(1,"grab.short");
            Run(26);
            var pelvis = world.Bones(0)[0].GetComponent<Rigidbody>();
            pelvis.position -= Vector3.up*.51f;
            Run(1);
            Assert.That(world.Fighter(0).Phase, Is.EqualTo(Phase.Down));
            Assert.That(world.Fighter(1).Phase, Is.EqualTo(Phase.Recovery));
            CollectionAssert.AreEqual(new[]{"grab0","release0","fall0"},events);
        }

        [Test]
        public void ForwardStepAfterRetreatRestoresRange()
        {
            Round();
            world.TryMove(0,"step.out");
            Run(45);
            Assert.That(world.Center(1).x-world.Center(0).x,Is.GreaterThan(1.74f));
            world.TryMove(1,"step.in");
            Run(45);
            Assert.That(world.Center(1).x-world.Center(0).x,Is.LessThan(1.47f));
            world.TryMove(0,"punch.quick");
            Run(50);
            CollectionAssert.AreEqual(new[]{"hit1"},events);
        }

        [Test]
        public void TestOnlyJabUsesExistingParserProtocolAndHand()
        {
            var jab = new MoveDefinition("punch.jab_left",Technique.Punch,Limb.LeftHand,9,7,18,
                .14f,.14f,.28f,.12f,new Vector3(.94f,1.71f,.07f));
            data.moves = data.moves.Concat(new[]{jab}).ToArray();
            data.Validate();
            Round();
            string move = new GermanCommands("punch.jab_left|Linke Gerade").Parse("Linke Gerade!");
            byte[] packet = Protocol.Pack(Message.Move,100,1,w=>{w.Write(1); w.Write(90); w.Write(move);});
            using var reader = new BinaryReader(new MemoryStream(packet));
            Assert.IsTrue(Protocol.Header(reader,100,out var type,out var round));
            Assert.That(type, Is.EqualTo(Message.Move));
            var gate = new CommandGate(data.MoveIds);
            int serial=reader.ReadInt32(), tick=reader.ReadInt32();
            move = Protocol.Text(reader);
            Assert.IsNull(gate.Check(1,serial,tick,90,move,true));
            Assert.IsNull(world.TryMove(1,move));
            Assert.That(world.Fighter(1).Stamina,Is.EqualTo(91));
            Run(40,1,8);
            CollectionAssert.AreEqual(new[]{"hit0"},events,trace);
        }
    }
}
