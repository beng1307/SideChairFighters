using System;

namespace SCF
{
    // Only the participant authenticated by this transport can supply Packet.
    public interface ILink : IDisposable
    {
        bool Online { get; }
        bool IsHost { get; }
        bool Busy { get; }
        bool InRoom { get; }
        bool HasPeer { get; }
        string LocalName { get; }
        string PeerName { get; }
        string Code { get; }
        string Status { get; }
        ulong Session { get; }
        event Action<byte[]> Packet;
        void Create();
        void Join(string code);
        void Invite();
        void SetPhase(string phase);
        void Pump();
        void Leave();
        void Send(byte[] packet, bool reliable);
    }

    public static class DemoVersion
    {
        public const int Protocol = 3;
        public const string Build = "SCF-261227-02";
        public static string Content = "ring-1";
        public static uint AppId = 480;
    }
}
