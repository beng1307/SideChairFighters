using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SCF.Tests
{
    // One authenticated endpoint per seat. We can reorder individual messages without bypassing serialization.
    public sealed class NetworkPlayTests
    {
        const ulong Key = 0xffeeddccbb997755UL;
        sealed class Endpoint : ILink
        {
            public Endpoint Other;
            public readonly Queue<byte[]> Inbox = new Queue<byte[]>();
            public byte[] Pose, PreviousPose, Move, Hit;
            public bool Hold = true;
            public bool IsHost { get; set; }
            public bool Online => true;
            public bool Busy => false;
            public bool InRoom { get; private set; } = true;
            public bool HasPeer => InRoom && Other.InRoom;
            public string LocalName => IsHost ? "Rot" : "Blau";
            public string PeerName => Other.LocalName;
            public string Code => "TEST";
            public string Status => "Test";
            public ulong Session => InRoom ? Key : 0;
            public event Action<byte[]> Packet;
            public void Create() => throw new NotSupportedException();
            public void Join(string code) => throw new NotSupportedException();
            public void Invite() => throw new NotSupportedException();
            public void SetPhase(string phase) { }
            public void Leave() { InRoom = false; Inbox.Clear(); }
            public void Dispose() => Leave();

            public void Pump()
            {
                if (!Hold)
                    while (Inbox.Count != 0) Packet?.Invoke(Inbox.Dequeue());
            }

            public void Send(byte[] packet, bool reliable)
            {
                using var reader = new BinaryReader(new MemoryStream(packet));
                Assert.IsTrue(Protocol.Header(reader, Key, out var op, out _));
                Assert.That(reliable, Is.EqualTo(op != Message.Pose));
                if (op == Message.Pose)
                {
                    // Simulate a burst of lost poses. The test explicitly delivers selected full frames.
                    PreviousPose = Pose;
                    Pose = packet;
                    return;
                }
                if (op == Message.Move) Move = packet;
                if (op == Message.Cue)
                {
                    reader.ReadInt32();
                    if (Protocol.Text(reader) == "hit")
                    {
                        Hit = packet;
                        Other.Inbox.Enqueue(packet); // duplicate arrives while the fight is still active
                    }
                }
                Other.Inbox.Enqueue(packet);
            }
        }

        Endpoint red, blue;
        MatchSession host, guest;
        FightCatalog data;
        GameObject floor;
        SimulationMode previousSimulation;
        float previousStep;

        [SetUp]
        public void SetUp()
        {
            previousSimulation = Physics.simulationMode;
            previousStep = Time.fixedDeltaTime;
            Physics.simulationMode = SimulationMode.Script;
            Time.fixedDeltaTime = .02f;
            data = ScriptableObject.CreateInstance<FightCatalog>();
            floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.localScale = new Vector3(8, .2f, 6);
            floor.transform.position = new Vector3(0, -.1f, 0);
            red = new Endpoint { IsHost = true };
            blue = new Endpoint { Other = red };
            red.Other = blue;
            host = new MatchSession(red, data);
            guest = new MatchSession(blue, data);
            host.Update();
            guest.Update();
            Assert.IsFalse(host.Connected || guest.Connected);
            red.Hold = blue.Hold = false;
        }

        [TearDown]
        public void TearDown()
        {
            host.Dispose();
            guest.Dispose();
            floor.SetActive(false);
            Object.Destroy(floor);
            Object.Destroy(data);
            Physics.simulationMode = previousSimulation;
            Time.fixedDeltaTime = previousStep;
        }

        void Exchange()
        {
            for (int i = 0; i < 3; i++)
            {
                host.Update();
                guest.Update();
            }
        }

        [TestCase("different", 1)]
        [TestCase(null, 0)]
        public void IncompatibleBuildOrWrongRoleCannotCompleteHandshake(string build, int sender)
        {
            red.Inbox.Clear();
            red.Inbox.Enqueue(Protocol.Pack(Message.Hello, Key, 0, w =>
            {
                w.Write(build ?? DemoVersion.Build);
                w.Write(DemoVersion.Content);
                w.Write((byte)sender);
            }));
            host.Update();
            Assert.IsFalse(host.Connected);
            Assert.That(host.Phase, Is.EqualTo(Stage.Home));
            Assert.That(host.Error, Is.Not.Null.And.Not.Empty);
        }

        [Test]
        public void HandshakeNeedsBothDirectionsAndReadyClearsOnProfileChange()
        {
            host.ToggleReady();
            host.Update(); // Host has heard Hello but hasn't received an acknowledgement.
            Assert.IsFalse(host.Connected);
            Assert.IsFalse(host.Ready[0]);
            Exchange();
            Assert.IsTrue(host.Connected && guest.Connected);
            guest.ToggleReady();
            Exchange();
            Assert.IsTrue(host.Ready[1] && guest.Ready[1]);
            guest.Choose(2);
            Exchange();
            Assert.IsFalse(host.Ready[1] || guest.Ready[1]);
            Assert.AreEqual(2, host.Profiles[1]);
            host.ToggleReady();
            host.Choose(2);
            Exchange();
            Assert.IsFalse(host.Ready[0] || guest.Ready[0]);
            red.Inbox.Enqueue(Protocol.Pack(Message.Ready, Key, 0, w => { w.Write((byte)1); w.Write(true); }));
            red.Inbox.Enqueue(Protocol.Pack(Message.Ready, Key, 0, w => { w.Write((byte)2); w.Write((byte)9); }));
            red.Inbox.Enqueue(Protocol.Pack(Message.Choice, Key, 0, w => w.Write((byte)3)));
            red.Inbox.Enqueue(Protocol.Pack(Message.Load, Key, 1, w => { w.Write((byte)0); w.Write((byte)1); }));
            Exchange();
            Assert.IsFalse(host.Ready[1]);
            Assert.That(host.Profiles, Is.EqualTo(new[] { 2, 2 }));
            Assert.That(host.Phase, Is.EqualTo(Stage.Lobby));
            Assert.IsNull(host.World);
        }

        void Load()
        {
            Exchange();
            host.Choose(2);
            guest.Choose(2);
            Exchange();
            host.ToggleReady();
            guest.ToggleReady();
            host.Update();
            Assert.That(host.Phase, Is.EqualTo(Stage.Loading));
            Assert.That(guest.Phase, Is.EqualTo(Stage.Lobby));
            red.Inbox.Enqueue(Protocol.Pack(Message.Loaded, Key, 1, w => { w.Write((byte)1); w.Write((byte)2); }));
            host.Update();
            Assert.That(host.Phase, Is.EqualTo(Stage.Loading));
            Exchange();
            Assert.IsNotNull(host.World.Bones(1)[5].GetComponent<Rigidbody>());
            Assert.IsNull(guest.World.Bones(1)[5].GetComponent<Rigidbody>());
        }

        void Advance(int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                host.Fixed();
                guest.Fixed();
                Physics.Simulate(.02f);
            }
        }

        void StartFight()
        {
            Assert.That(host.Phase, Is.EqualTo(Stage.Countdown));
            Assert.That(guest.Phase, Is.EqualTo(Stage.Countdown));
            guest.Submit("kick.front");
            host.Submit("kick.front");
            Physics.SyncTransforms();
            Advance(159);
            Assert.That(host.Phase, Is.EqualTo(Stage.Countdown));
            Advance(1);
            Assert.That(host.Phase, Is.EqualTo(Stage.Fighting));
            // Physics is intentionally faster than wall time. Request the host's current tick through the real ping path.
            blue.Send(Protocol.Pack(Message.Ping, Key, host.Round, w => w.Write(Time.realtimeSinceStartupAsDouble)), true);
            blue.Inbox.Enqueue(red.Pose);
            blue.Inbox.Enqueue(red.PreviousPose);
            blue.Inbox.Enqueue(red.Pose);
            Exchange();
            blue.Inbox.Enqueue(Protocol.Pack(Message.Ack, Key, host.Round-1, w => w.Write(0)));
            Exchange();
            Assert.That(guest.Phase, Is.EqualTo(Stage.Fighting));
            Assert.That(guest.Snapshots, Is.EqualTo(1));
            Assert.That(host.Attempts, Is.Zero);
            Assert.That(host.Hits, Is.Zero);
        }

        [Test]
        public void GuestCircleMovesBothAxesAndReplicatesRotation()
        {
            Load();
            StartFight();
            host.OpenTraining();
            guest.OpenTraining();
            Assert.IsFalse(host.Training || guest.Training);
            var begin=host.World.Center(1);
            guest.Submit("move.circle");
            Exchange();
            Assert.AreEqual("move.circle",host.World.Fighter(1).ActionId);
            Advance(100);
            blue.Inbox.Enqueue(red.Pose);
            Exchange();
            var end=host.World.Center(1);
            Assert.Greater(Mathf.Abs(begin.z-end.z),.55f);
            Assert.Greater(Mathf.Abs(begin.x-end.x),.55f);
            Assert.Less(Vector3.Distance(guest.World.Center(1),end),.08f);
            Assert.Less(Quaternion.Angle(guest.World.Bones(1)[1].rotation,host.World.Bones(1)[1].rotation),5);
            Assert.AreEqual(0,host.Hits);
        }

        byte[] Command(ulong session, int round, int tick, string move) =>
            Protocol.Pack(Message.Move, session, round, w => { w.Write(42); w.Write(tick); w.Write(move); });

        [Test]
        public void RejectsWrongSessionOldRoundMalformedCommandsAndGuestResults()
        {
            Load();
            StartFight();
            float before = host.World.Fighter(1).Stamina;
            var valid = Command(Key, 1, host.Tick, "punch.quick");
            var suffix = (byte[])valid.Clone();
            Array.Resize(ref suffix, suffix.Length + 1);
            var missing = (byte[])valid.Clone();
            Array.Resize(ref missing, missing.Length - 1);
            red.Inbox.Enqueue(Command(Key - 1, 1, host.Tick, "punch.quick"));
            red.Inbox.Enqueue(Command(Key, 0, host.Tick, "kick.front"));
            red.Inbox.Enqueue(suffix);
            red.Inbox.Enqueue(missing);
            red.Inbox.Enqueue(Protocol.Pack(Message.Move, Key, 1));
            red.Inbox.Enqueue(Protocol.Pack(Message.Result, Key, 1, w => w.Write((byte)1)));
            red.Inbox.Enqueue(Protocol.Pack(Message.Cue, Key, 1, w => { w.Write(1); w.Write("hit"); w.Write((byte)0); }));
            red.Inbox.Enqueue(Command(Key, 1, host.Tick - 31, "punch.quick"));
            Exchange();
            Assert.That(host.Attempts, Is.Zero);
            Assert.That(host.Hits, Is.Zero);
            Assert.That(host.Winner, Is.EqualTo(-1));
            Assert.That(host.World.Fighter(1).Stamina, Is.EqualTo(before));
            Assert.That(host.Phase, Is.EqualTo(Stage.Fighting));
            host.Submit("guard.high");
            Assert.That(host.Attempts, Is.EqualTo(1));
            Assert.That(host.World.Fighter(0).Stamina, Is.LessThan(before));
        }

        [Test]
        public void GuestPunchCostsOnceAndBothSeeTheSameKnockoutAndRematches()
        {
            data.toni.health = 1;
            Load();
            byte[] stale = null;
            for (int round = 1; round <= 4; round++)
            {
                StartFight();
                Assert.That(host.Round, Is.EqualTo(round));
                Assert.That(guest.Round, Is.EqualTo(round));
                if (stale != null)
                {
                    red.Inbox.Enqueue(stale);
                    red.Inbox.Enqueue(Command(Key, round - 1, host.Tick, "kick.front"));
                    Exchange();
                    Assert.That(host.Attempts, Is.Zero);
                }
                var attacker = host.World.Fighter(1);
                float before = attacker.Stamina;
                guest.Submit("punch.quick");
                stale = blue.Move;
                Assert.IsNotNull(stale);
                red.Inbox.Enqueue(stale);
                Exchange();
                Assert.That(host.Attempts, Is.EqualTo(1));
                Assert.That(guest.LastAccepted, Is.EqualTo(1));
                Assert.That(attacker.Stamina, Is.EqualTo(before - 12).Within(.001f));
                Assert.That(host.World.Fighter(0).Stamina, Is.EqualTo(before));
                Assert.That(guest.Hits, Is.Zero);
                Advance(35);
                Assert.That(host.Winner, Is.EqualTo(1), "Guest glove must contact the host after countdown.");
                Assert.IsNotNull(red.Hit);
                blue.Inbox.Enqueue(red.Hit);
                Exchange();
                Assert.That(host.Hits, Is.EqualTo(1));
                Assert.That(guest.Hits, Is.EqualTo(1));
                Assert.That(guest.CueTick, Is.EqualTo(host.CueTick));
                Assert.That(guest.CueTick, Is.GreaterThanOrEqualTo(160));
                Assert.That(guest.Winner, Is.EqualTo(host.Winner));
                if (round == 4) break;
                guest.Rematch();
                Exchange();
                Assert.That(host.Phase, Is.EqualTo(Stage.Result));
                Assert.That(guest.Votes, Is.EqualTo(new[] { false, true }));
                host.Rematch();
                Exchange();
            }
            guest.ToLobby();
            Exchange();
            Assert.IsTrue(host.Connected && guest.Connected);
            Assert.That(host.Phase, Is.EqualTo(Stage.Lobby));
            Assert.That(guest.Phase, Is.EqualTo(Stage.Lobby));
            Assert.IsNull(host.World);
            Assert.IsNull(guest.World);
        }

        [Test]
        public void LosingGuestDuringHoldDisposesBothWorlds()
        {
            Load();
            StartFight();
            guest.Submit("grab.short");
            Exchange();
            Advance(26);
            Exchange();
            Assert.That(host.World.Fighter(1).Phase, Is.EqualTo(Phase.Holding));
            var glove = host.World.Bones(1)[5];
            guest.Leave();
            host.Update();
            Assert.IsFalse(host.Connected);
            Assert.That(host.Error, Is.Not.Null.And.Not.Empty);
            Assert.That(host.Phase, Is.EqualTo(Stage.Lobby));
            Assert.IsFalse(glove.gameObject.activeInHierarchy);
            Assert.IsNull(host.World);
            Assert.IsNull(guest.World);
        }
    }
}
