using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace SCF
{
    public enum Message : byte { Hello, Ack, Ping, Pong, Choice, Ready, Seats, Load, Loaded, Start, Move, Reply, Pose, Cue, Result, Rematch, Lobby }

    public static class Protocol
    {
        const uint Tag = 0x31464353;
        public static byte[] Pack(Message op, ulong session, int round, Action<BinaryWriter> payload = null)
        {
            using var stream = new MemoryStream(512);
            using var w = new BinaryWriter(stream);
            w.Write(Tag); w.Write((byte)DemoVersion.Protocol); w.Write((byte)op);
            w.Write(session); w.Write(round);
            payload?.Invoke(w);
            if (stream.Length > 1024) throw new InvalidDataException();
            return stream.ToArray();
        }
        public static bool Header(BinaryReader r, ulong session, out Message op, out int round)
        {
            op = default; round = 0;
            if (session == 0 || r.BaseStream.Length < 18 || r.BaseStream.Length > 1024 ||
                r.ReadUInt32() != Tag || r.ReadByte() != DemoVersion.Protocol) return false;
            op = (Message)r.ReadByte();
            if (op > Message.Lobby || r.ReadUInt64() != session) return false;
            round = r.ReadInt32();
            return round >= 0;
        }
        public static void End(BinaryReader r)
        {
            if (r.BaseStream.Position != r.BaseStream.Length) throw new InvalidDataException();
        }
        public static string Text(BinaryReader r, int max = 64)
        {
            string s = r.ReadString();
            if (s.Length > max) throw new InvalidDataException();
            return s;
        }
    }

    public sealed class CommandGate
    {
        readonly HashSet<string> allowed;
        readonly int[] last = new int[2];
        public CommandGate(IEnumerable<string> moves) => allowed = new HashSet<string>(moves);
        public string Check(int side, int serial, int inputTick, int hostTick, string id, bool playing)
        {
            if (side < 0 || side > 1 || serial <= last[side]) return "Doppelter Befehl";
            last[side] = serial;
            if (!playing) return "Runde nicht aktiv";
            if ((long)inputTick < hostTick-30L || (long)inputTick > hostTick+8L) return "Zu spät";
            return allowed.Contains(id) ? null : "Unbekannte Aktion";
        }
    }
}
