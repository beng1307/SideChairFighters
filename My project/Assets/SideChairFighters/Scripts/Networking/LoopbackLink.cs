using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace SCF
{
    // Private two-process harness. Only the framing and delivery policy differ from Steam.
    public sealed class LoopbackLink : ILink
    {
        const int Port = 39714;
        readonly System.Random random = new System.Random(147);
        readonly byte[] buffer = new byte[16384];
        readonly List<(double time, byte[] bytes)> queue = new List<(double, byte[])>();
        TcpListener listener;
        TcpClient client;
        int filled;
        readonly bool noisy;
        double reliableAt;
        public int Dropped { get; private set; }
        public bool Busy => false;
        public bool Online => true;
        public bool IsHost => listener != null;
        public bool InRoom => IsHost || client != null;
        public bool HasPeer => client != null;
        public string LocalName => IsHost ? "Test Rot" : "Test Blau";
        public string PeerName => IsHost ? "Test Blau" : "Test Rot";
        public string Code => "LOCAL";
        public string Status { get; private set; } = "Lokaler Testtransport";
        public ulong Session { get; private set; }
        public event Action<byte[]> Packet;
        public LoopbackLink(bool noisy) { this.noisy = noisy; }
        public void Create()
        {
            Leave();
            try
            {
                listener = new TcpListener(IPAddress.Loopback, Port);
                listener.Start(1);
                Session = (ulong)DateTime.UtcNow.Ticks;
            }
            catch(SocketException) { Leave(); Status = "Lokaler Testport belegt."; }
        }
        public void Join(string code)
        {
            Leave();
            try { client = new TcpClient(); client.Connect(IPAddress.Loopback, Port); Connect(); }
            catch(SocketException) { Leave(); Status = "Test-Host zuerst starten."; }
        }
        void Connect()
        {
            client.NoDelay = true;
            client.SendTimeout = 150;
            Status = noisy ? "Test lokal · 100 ms RTT ± Jitter · 2 % Verlust" : "Test lokal · TCP";
        }
        public void SetPhase(string phase) {}
        public void Invite() {}
        public void Pump()
        {
            try
            {
                if (IsHost && !HasPeer && listener.Pending())
                {
                    client = listener.AcceptTcpClient();
                    Connect();
                    var key = BitConverter.GetBytes(Session);
                    client.GetStream().Write(key, 0, key.Length);
                }
                if (!HasPeer) return;
                var stream = client.GetStream();
                for (int i = 0; i < 64 && queue.Count > 0 && queue[0].time <= Time.realtimeSinceStartupAsDouble; i++)
                {
                    var bytes = queue[0].bytes;
                    stream.Write(bytes, 0, bytes.Length);
                    queue.RemoveAt(0);
                }
                // Readability includes EOF. Data can arrive between two separate availability checks.
                if (client.Client.Poll(0, SelectMode.SelectRead))
                {
                    int received = stream.Read(buffer, filled, buffer.Length - filled);
                    if (received == 0) { Leave(); return; }
                    filled += received;
                }
                if (Session == 0)
                {
                    if (filled < 8) return;
                    Session = BitConverter.ToUInt64(buffer, 0);
                    Consume(8);
                }
                for (int i = 0; i < 64 && filled >= 2; i++)
                {
                    int n = BitConverter.ToUInt16(buffer, 0);
                    if (n > 1024 || n == 0) { Leave(); return; }
                    if (filled < 2+n) break;
                    var bytes = new byte[n];
                    Buffer.BlockCopy(buffer, 2, bytes, 0, n);
                    Consume(n+2);
                    Packet?.Invoke(bytes);
                }
            }
            catch(Exception e) when (e is SocketException || e is System.IO.IOException || e is ObjectDisposedException)
            { Leave(); Status = "Testverbindung beendet."; }
        }
        void Consume(int count)
        {
            filled -= count;
            Buffer.BlockCopy(buffer, count, buffer, 0, filled);
        }
        public void Send(byte[] packet, bool reliable)
        {
            if (!HasPeer || queue.Count >= 128) return;
            if (noisy && !reliable && random.NextDouble() < .02) { Dropped++; return; }
            var frame = new byte[packet.Length+2];
            Buffer.BlockCopy(BitConverter.GetBytes((ushort)packet.Length), 0, frame, 0, 2);
            Buffer.BlockCopy(packet, 0, frame, 2, packet.Length);
            var arrival = Time.realtimeSinceStartupAsDouble + (noisy ? random.Next(25,76)*.001 : 0);
            if (reliable) reliableAt = arrival = Math.Max(arrival,reliableAt);
            int i = queue.FindIndex(x => x.time > arrival);
            queue.Insert(i < 0 ? queue.Count : i, (arrival, frame));
        }
        public void Leave()
        {
            client?.Close(); client = null;
            listener?.Stop(); listener = null;
            filled = 0; Session = 0; queue.Clear();
        }
        public void Dispose() => Leave();
    }
}
