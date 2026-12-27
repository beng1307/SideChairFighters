using System;
using System.Runtime.InteropServices;
using Steamworks;

namespace SCF
{
    // One instance per validated peer. Steam authenticates the identity, the protocol validates the session.
    sealed class SteamChannel : IDisposable
    {
        const int Channel = 0x5343;
        const int MaxBytes = 1024;
        readonly IntPtr[] native = new IntPtr[32];
        readonly byte[][] copies = new byte[32][];
        SteamNetworkingIdentity remote;
        public ulong Peer { get; private set; }

        public SteamChannel(ulong peer)
        {
            Peer = peer;
            remote.SetSteamID64(peer);
        }

        public bool Send(byte[] packet, bool reliable)
        {
            if (Peer == 0 || packet == null || packet.Length < 1 || packet.Length > MaxBytes) return false;
            int flags = reliable ? Constants.k_nSteamNetworkingSend_ReliableNoNagle :
                Constants.k_nSteamNetworkingSend_UnreliableNoDelay;
            var pinned = GCHandle.Alloc(packet, GCHandleType.Pinned);
            try
            {
                var result = SteamNetworkingMessages.SendMessageToUser(ref remote, pinned.AddrOfPinnedObject(),
                    (uint)packet.Length, flags, Channel);
                return result == EResult.k_EResultOK || (!reliable && result == EResult.k_EResultIgnored);
            }
            finally { pinned.Free(); }
        }

        public void Receive(Action<byte[]> deliver)
        {
            int count = SteamNetworkingMessages.ReceiveMessagesOnChannel(Channel, native, native.Length);
            if (count < 1) return;
            int valid = 0;
            try
            {
                for (int i = 0; i < count; ++i)
                {
                    var message = SteamNetworkingMessage_t.FromIntPtr(native[i]);
                    if (message.m_cbSize < 1 || message.m_cbSize > MaxBytes || message.m_pData == IntPtr.Zero ||
                        message.m_identityPeer.GetSteamID64() != Peer) continue;
                    var bytes = new byte[message.m_cbSize];
                    Marshal.Copy(message.m_pData, bytes, 0, bytes.Length);
                    copies[valid++] = bytes;
                }
            }
            finally
            {
                // A delivered packet can leave the room or shut down Steam. Release native memory first.
                for (int i = 0; i < count; ++i)
                    if (native[i] != IntPtr.Zero) SteamNetworkingMessage_t.Release(native[i]);
            }
            try
            {
                for (int i = 0; i < valid && Peer != 0; ++i) deliver?.Invoke(copies[i]);
            }
            finally { Array.Clear(copies, 0, valid); }
        }

        public void Dispose()
        {
            if (Peer == 0) return;
            Peer = 0;
            SteamNetworkingMessages.CloseSessionWithUser(ref remote);
        }
    }
}
