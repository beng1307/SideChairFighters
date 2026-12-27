using System;
using System.IO;
using System.Text;
using NUnit.Framework;

namespace SCF.Tests
{
    public sealed class NetworkTests
    {
        const ulong Session = 0xffeeddccbb997755UL;
        const string Jab = "punch.jab_left";

        static bool Accept(byte[] frame, ulong session = Session)
        {
            using var reader = new BinaryReader(new MemoryStream(frame));
            return Protocol.Header(reader, session, out _, out _);
        }

        [Test]
        public void EveryMessageRoundTripsWithTheFullSessionId()
        {
            foreach (Message op in Enum.GetValues(typeof(Message)))
            {
                var frame = Protocol.Pack(op, Session, 17);
                using var reader = new BinaryReader(new MemoryStream(frame));
                Assert.That(Protocol.Header(reader, Session, out var kind, out int round), Is.True);
                Assert.That(kind, Is.EqualTo(op));
                Assert.That(round, Is.EqualTo(17));
                Protocol.End(reader);
            }
        }

        [Test]
        public void ForeignHeadersTruncationAndExcessBytesAreRefused()
        {
            var frame = Protocol.Pack(Message.Move, Session, 4);
            Assert.That(Accept(frame, Session - 1), Is.False);
            Assert.That(Accept(Protocol.Pack(Message.Move, 0, 4), 0), Is.False);
            Assert.That(Accept(Protocol.Pack(Message.Move, Session, -1)), Is.False);
            Assert.That(Accept(Protocol.Pack((Message)255, Session, 1)), Is.False);
            for (int i = 0; i < frame.Length; i++)
            {
                byte[] prefix = new byte[i];
                Array.Copy(frame, prefix, i);
                Assert.That(Accept(prefix), Is.False);
            }
            foreach (int i in new[] { 0, 1, 2, 3, 4 })
            {
                var changed = (byte[])frame.Clone();
                changed[i] ^= 0xff;
                Assert.That(Accept(changed), Is.False);
            }
            var large = Protocol.Pack(Message.Pose, Session, 2, w => w.Write(new byte[1024 - frame.Length]));
            Assert.That(Accept(large), Is.True);
            Array.Resize(ref large, 1025);
            Assert.That(Accept(large), Is.False);
            Assert.Throws<InvalidDataException>(() =>
                Protocol.Pack(Message.Pose, Session, 2, w => w.Write(new byte[1025 - frame.Length])));
        }

        [Test]
        public void PayloadBoundsAndTrailingDataAreChecked()
        {
            var frame = Protocol.Pack(Message.Move, Session, 2, w => { w.Write(new string('x', 33)); w.Write(true); });
            using var reader = new BinaryReader(new MemoryStream(frame), new UTF8Encoding(false, true));
            Assert.That(Protocol.Header(reader, Session, out _, out _), Is.True);
            Assert.Throws<InvalidDataException>(() => Protocol.Text(reader, 32));
            Assert.Throws<InvalidDataException>(() => Protocol.End(reader));
        }

        [Test]
        public void JabVariantUsesTheSameMessageAndGateRegardlessOfCatalogOrder()
        {
            var frame = Protocol.Pack(Message.Move, Session, 3, w => { w.Write(8); w.Write(1234); w.Write(Jab); });
            using var reader = new BinaryReader(new MemoryStream(frame));
            Assert.That(Protocol.Header(reader, Session, out Message op, out int round), Is.True);
            Assert.That(op, Is.EqualTo(Message.Move));
            Assert.That(round, Is.EqualTo(3));
            int serial = reader.ReadInt32(), tick = reader.ReadInt32();
            string move = Protocol.Text(reader, 32);
            Protocol.End(reader);
            Assert.That(move, Is.EqualTo(Jab));
            foreach (var list in new[] { new[] { Jab, "punch.quick" }, new[] { "punch.quick", Jab } })
                Assert.That(new CommandGate(list).Check(1, serial, tick, tick, move, true), Is.Null);
            Assert.That(new CommandGate(new[] { "punch.quick" }).Check(1, serial, tick, tick, move, true), Is.Not.Null);
        }

        [TestCase(-1, 1, 100, true, false)]
        [TestCase(2, 1, 100, true, false)]
        [TestCase(0, 0, 100, true, false)]
        [TestCase(1, 1, 100, false, false)]
        [TestCase(0, 1, 69, true, false)]
        [TestCase(0, 1, 70, true, true)]
        [TestCase(1, 1, 108, true, true)]
        [TestCase(1, 1, 109, true, false)]
        [TestCase(1, 1, int.MinValue, true, false)]
        [TestCase(1, 1, int.MaxValue, true, false)]
        public void OnlyCurrentCommandsFromTheTwoSeatsAreEligible(int side, int serial, int tick, bool playing, bool expected)
        {
            var gate = new CommandGate(new[] { Jab });
            Assert.That(gate.Check(side, serial, tick, 100, Jab, playing) == null, Is.EqualTo(expected));
        }

        [Test]
        public void SerialNumbersAreIndependentPerSeatAndCannotBeReplayed()
        {
            var gate = new CommandGate(new[] { Jab });
            for (int side = 0; side < 2; side++)
            {
                Assert.That(gate.Check(side, 5, 80, 85, Jab, true), Is.Null);
                Assert.That(gate.Check(side, 5, 80, 85, Jab, true), Is.Not.Null);
                Assert.That(gate.Check(side, 4, 80, 85, Jab, true), Is.Not.Null);
                Assert.That(gate.Check(side, 6, 80, 85, Jab, true), Is.Null);
            }
        }
    }
}
