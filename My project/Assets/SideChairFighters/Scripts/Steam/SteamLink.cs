using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Steamworks;
using UnityEngine;

namespace SCF
{
    // One instance for the lifetime of the menu, lobby and arena. All API calls run on the main thread.
    public sealed class SteamLink : ILink
    {
        static SteamLink active;
        readonly List<IDisposable> subscriptions = new List<IDisposable>();
        readonly List<Attempt> requests = new List<Attempt>();
        Attempt current;
        SteamChannel channel;
        ulong account, owner;
        CSteamID room;
        bool initialized, disposed, overlay;
        string notice;
        double nextCheck;
        static double Now => Time.realtimeSinceStartupAsDouble;

        public bool Online { get; private set; }
        public bool Busy => current != null;
        public bool InRoom => room != CSteamID.Nil;
        public bool IsHost => InRoom && account == owner;
        public bool HasPeer => channel != null;
        public ulong Session { get; private set; }
        public string LocalName { get; private set; } = "Du";
        public string PeerName { get; private set; } = "";
        public string Code => InRoom ? SteamLobby.Code((ulong)room) : "";
        public string Status => notice ?? (overlay ? "Steam bereit" : "Steam bereit · Overlay fehlt, Code verwenden");
        public event Action<byte[]> Packet;

        public SteamLink()
        {
            if (active != null) { notice = "Steam ist in diesem Spiel schon aktiv."; return; }
            try
            {
                if (DemoVersion.AppId == 0) { notice = "Steam-App-ID ist nicht eingerichtet."; return; }
                if (!SteamAPI.IsSteamRunning()) { notice = "Steam starten und Spiel erneut öffnen."; return; }
                if (!Initialize()) return;
                active = this;
                initialized = true;
                if ((uint)SteamUtils.GetAppID() != DemoVersion.AppId)
                {
                    notice = "Falsche Steam-App-ID. Bitte die Original-ZIP verwenden.";
                    Dispose();
                    return;
                }

                subscriptions.Add(Callback<GameLobbyJoinRequested_t>.Create(e => Join(SteamLobby.Code((ulong)e.m_steamIDLobby))));
                subscriptions.Add(Callback<LobbyChatUpdate_t>.Create(OnMembersChanged));
                subscriptions.Add(Callback<LobbyKicked_t>.Create(e =>
                {
                    if (InRoom && e.m_ulSteamIDLobby == (ulong)room) Abort("Du hast die Lobby verlassen.");
                }));
                subscriptions.Add(Callback<SteamNetworkingMessagesSessionRequest_t>.Create(OnRequest));
                subscriptions.Add(Callback<SteamNetworkingMessagesSessionFailed_t>.Create(e =>
                {
                    if (channel?.Peer == e.m_info.m_identityRemote.GetSteamID64())
                        Abort("Steam-Verbindung verloren. Bitte eine neue Runde erstellen.");
                }));
                subscriptions.Add(Callback<SteamServersDisconnected_t>.Create(_ => Disconnect()));
                subscriptions.Add(Callback<SteamServersConnected_t>.Create(_ => SignIn()));
                SteamNetworkingUtils.InitRelayNetworkAccess();
                SignIn();
                string code = SteamLobby.LaunchCode(Environment.GetCommandLineArgs());
                if (code == null && SteamApps.GetLaunchCommandLine(out var args, 4096) > 0)
                    code = SteamLobby.LaunchCode(args.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                if (code != null) Join(code);
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException ||
                ex is BadImageFormatException || ex is PlatformNotSupportedException || ex is InvalidOperationException ||
                ex is IOException || ex is UnauthorizedAccessException)
            {
                notice = ex is IOException || ex is UnauthorizedAccessException
                    ? "Steam-Testdatei nicht lesbar. Bitte ZIP vollständig entpacken."
                    : "Steam-Bibliothek fehlt oder passt nicht. Bitte Win64-ZIP vollständig entpacken.";
                Dispose();
            }
        }

        bool Initialize()
        {
            string folder = Path.GetDirectoryName(Application.dataPath);
            string file = Path.Combine(folder, "steam_appid.txt");
            if (DemoVersion.AppId == 480)
            {
                if (Application.isEditor) { notice = "Für Steam den privaten Windows-Build starten."; return false; }
                if (!File.Exists(file) || File.ReadAllText(file).Trim() != "480")
                {
                    notice = "steam_appid.txt neben der EXE fehlt oder ist falsch.";
                    return false;
                }
            }
            else if (File.Exists(file))
            {
                notice = "Unerwartete steam_appid.txt im Release.";
                return false;
            }

            // Steam reads the development ID relative to the working directory, even when started via a shortcut.
            string previous = Directory.GetCurrentDirectory();
            try
            {
                if (DemoVersion.AppId == 480) Directory.SetCurrentDirectory(folder);
                var result = SteamAPI.InitEx(out _);
                if (result == ESteamAPIInitResult.k_ESteamAPIInitResult_OK) return true;
                notice = "Steam-Start fehlgeschlagen (" + result + "). Anmeldung und App-ID prüfen.";
                return false;
            }
            finally
            {
                if (DemoVersion.AppId == 480) Directory.SetCurrentDirectory(previous);
            }
        }

        void SignIn()
        {
            ulong id = (ulong)SteamUser.GetSteamID();
            if (id == 0 || !SteamUser.BLoggedOn()) { Disconnect(); return; }
            if (Online && id != account) Leave();
            if (!Online) notice = null;
            account = id;
            Online = true;
            overlay = SteamUtils.IsOverlayEnabled();
            LocalName = Name(SteamFriends.GetPersonaName(), "Du");
        }

        static string Name(string value, string fallback)
        {
            var result = new StringBuilder();
            var elements = StringInfo.GetTextElementEnumerator(value ?? "");
            while (elements.MoveNext() && result.Length < 24)
            {
                string s = elements.GetTextElement();
                if (char.IsControl(s[0]) || char.GetUnicodeCategory(s, 0) == UnicodeCategory.Format ||
                    s[0] == '<' || s[0] == '>') continue;
                result.Append(s);
            }
            string name = result.ToString().Trim();
            return name.Length == 0 ? fallback : name;
        }

        void Disconnect()
        {
            Online = false;
            Abort("Steam offline. Bitte im Steam-Client anmelden.");
        }

        sealed class Attempt
        {
            public ulong Target;
            public double Started;
            public IDisposable Callback;
        }

        public void Create()
        {
            if (!Online || Busy || InRoom) return;
            var call = SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, 2);
            if (!Begin(call, 0)) return;
            var request = current;
            var callback = CallResult<LobbyCreated_t>.Create((result, failure) =>
            {
                bool success = !failure && result.m_eResult == EResult.k_EResultOK;
                if (!Complete(request, result.m_ulSteamIDLobby, success)) return;
                if (!success || result.m_ulSteamIDLobby == 0) { Abort("Steam konnte keine Lobby erstellen."); return; }
                room = (CSteamID)result.m_ulSteamIDLobby;
                owner = account;
                if (SteamMatchmaking.GetLobbyOwner(room) != (CSteamID)owner ||
                    !SteamMatchmaking.SetLobbyMemberLimit(room, 2) || !Publish())
                {
                    Abort("Steam konnte die Lobbydaten nicht einrichten.");
                    return;
                }
                nextCheck = 0;
            });
            request.Callback = callback;
            callback.Set(call);
        }

        public void Join(string code)
        {
            if (!Online || Busy) return;
            if (!SteamLobby.TryCode(code, out var id)) { notice = "Ungültiger Code. Vollständige Steam-Lobby-ID einfügen."; return; }
            if (InRoom)
            {
                if (id != (ulong)room) notice = "Bitte erst die aktuelle Lobby verlassen.";
                return;
            }
            var call = SteamMatchmaking.JoinLobby((CSteamID)id);
            if (!Begin(call, id)) return;
            var request = current;
            var callback = CallResult<LobbyEnter_t>.Create((result, failure) =>
            {
                var response = (EChatRoomEnterResponse)result.m_EChatRoomEnterResponse;
                bool success = !failure && response == EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess;
                if (!Complete(request, result.m_ulSteamIDLobby, success)) return;
                if (!success)
                {
                    Abort(response == EChatRoomEnterResponse.k_EChatRoomEnterResponseFull
                        ? "Lobby ist voll." : "Lobby nicht verfügbar. Freundschaft und Code prüfen.");
                    return;
                }
                room = (CSteamID)result.m_ulSteamIDLobby;
                if (id != (ulong)room) { Abort("Steam meldet eine andere Lobby."); return; }
                owner = (ulong)SteamMatchmaking.GetLobbyOwner(room);
                ulong other = OtherMember();
                string error = SteamLobby.CheckJoin(key => SteamMatchmaking.GetLobbyData(room, key), account,
                    owner, other, SteamMatchmaking.GetLobbyMemberLimit(room), Friend(other), out ulong session);
                if (error != null) { Abort(error); return; }
                Session = session;
                Attach(owner);
            });
            request.Callback = callback;
            callback.Set(call);
        }

        bool Begin(SteamAPICall_t call, ulong target)
        {
            if (call == SteamAPICall_t.Invalid) { notice = "Steam hat die Anfrage abgelehnt."; return false; }
            current = new Attempt { Target = target, Started = Now };
            requests.Add(current);
            notice = target == 0 ? "Erstelle Lobby …" : "Betrete Lobby …";
            return true;
        }

        // Steam cannot cancel a submitted join. Also leave late successes unless a retry owns that exact room.
        bool Complete(Attempt request, ulong id, bool success)
        {
            requests.Remove(request);
            request.Callback.Dispose();
            if (current != request)
            {
                if (success && id != 0 && id != (ulong)room && current?.Target != id)
                    SteamMatchmaking.LeaveLobby((CSteamID)id);
                return false;
            }
            current = null;
            notice = null;
            return true;
        }

        bool Publish()
        {
            Session = BitConverter.ToUInt64(Guid.NewGuid().ToByteArray(), 0) | 1UL;
            return SteamLobby.Publish((key, value) => SteamMatchmaking.SetLobbyData(room, key, value), owner, Session)
                && SteamMatchmaking.SetLobbyJoinable(room, true);
        }

        public void SetPhase(string phase)
        {
            if (!IsHost) return;
            if (!SteamMatchmaking.SetLobbyData(room, SteamLobby.Prefix + "phase", phase) ||
                !SteamMatchmaking.SetLobbyJoinable(room, phase == "lobby"))
                Abort("Steam konnte die Spielphase nicht aktualisieren.");
        }

        public void Invite()
        {
            if (!IsHost || HasPeer) return;
            overlay = SteamUtils.IsOverlayEnabled();
            notice = null;
            if (overlay) SteamFriends.ActivateGameOverlayInviteDialog(room);
        }

        static bool Friend(ulong id) => id != 0 && SteamFriends.GetFriendRelationship((CSteamID)id) ==
            EFriendRelationship.k_EFriendRelationshipFriend;

        ulong OtherMember()
        {
            if (SteamMatchmaking.GetNumLobbyMembers(room) != 2) return 0;
            ulong a = (ulong)SteamMatchmaking.GetLobbyMemberByIndex(room, 0);
            ulong b = (ulong)SteamMatchmaking.GetLobbyMemberByIndex(room, 1);
            if (a == b) return 0;
            return a == account ? b : b == account ? a : 0;
        }

        void OnMembersChanged(LobbyChatUpdate_t change)
        {
            if (!InRoom || change.m_ulSteamIDLobby != (ulong)room) return;
            nextCheck = 0;
            if ((change.m_rgfChatMemberStateChange & (uint)EChatMemberStateChange.k_EChatMemberStateChangeEntered) != 0)
                return;
            ulong left = change.m_ulSteamIDUserChanged;
            if (left == account || left == owner) Abort("Die Steam-Lobby wurde geschlossen.");
            else if (left == channel?.Peer) GuestLeft();
        }

        void GuestLeft()
        {
            channel?.Dispose();
            channel = null;
            PeerName = "";
            if (!IsHost || !Publish()) { Abort("Die Steam-Verbindung wurde getrennt."); return; }
            notice = "Gast hat die Runde verlassen. Platz wieder frei.";
            nextCheck = Now + 0.4;
        }

        void CheckMembers()
        {
            if (SteamMatchmaking.GetLobbyOwner(room) != (CSteamID)owner ||
                SteamMatchmaking.GetLobbyMemberLimit(room) != 2)
            {
                Abort("Der Host hat die Lobby verlassen oder die Plätze geändert.");
                return;
            }
            ulong other = OtherMember();
            if (other == 0)
            {
                if (!IsHost || SteamMatchmaking.GetNumLobbyMembers(room) != 1 ||
                    (ulong)SteamMatchmaking.GetLobbyMemberByIndex(room, 0) != account)
                    Abort("Dein Platz oder der Host ist nicht mehr verfügbar.");
                else if (HasPeer) GuestLeft();
                return;
            }
            if (!Friend(other)) { Abort("Diese Runde ist für Steam-Freunde reserviert."); return; }
            if (!HasPeer && IsHost) Attach(other);
            else if (channel?.Peer != other)
            {
                if (IsHost) GuestLeft();
                else Abort("Der Host hat die Runde verlassen.");
            }
            else PeerName = Name(SteamFriends.GetFriendPersonaName((CSteamID)other), "Freund");
        }

        void Attach(ulong id)
        {
            channel = new SteamChannel(id);
            PeerName = Name(SteamFriends.GetFriendPersonaName((CSteamID)id), "Freund");
            notice = null;
        }

        void OnRequest(SteamNetworkingMessagesSessionRequest_t request)
        {
            ulong sender = request.m_identityRemote.GetSteamID64();
            if (channel?.Peer == sender && OtherMember() == sender && (ulong)SteamMatchmaking.GetLobbyOwner(room) == owner)
                SteamNetworkingMessages.AcceptSessionWithUser(ref request.m_identityRemote);
        }

        public void Pump()
        {
            if (!initialized) return;
            SteamAPI.RunCallbacks();
            double now = Now;
            if (Busy && now - current.Started > 15) Abort("Steam antwortet nicht. Bitte erneut versuchen.");
            while (requests.Count > 0 && now - requests[0].Started > 120)
            {
                requests[0].Callback.Dispose();
                requests.RemoveAt(0);
            }
            if (now >= nextCheck)
            {
                nextCheck = now + 0.5;
                if (SteamUser.BLoggedOn() != Online) SignIn();
                if (!Online) return;
                overlay = SteamUtils.IsOverlayEnabled();
                if (InRoom) CheckMembers();
            }
            channel?.Receive(Packet);
        }

        public void Send(byte[] packet, bool reliable)
        {
            if (HasPeer && !channel.Send(packet, reliable)) Abort("Steam konnte Spieldaten nicht senden.");
        }

        void Abort(string reason)
        {
            Leave();
            notice = reason;
        }

        public void Leave()
        {
            current = null;
            channel?.Dispose();
            channel = null;
            if (InRoom) SteamMatchmaking.LeaveLobby(room);
            room = CSteamID.Nil;
            Session = owner = 0;
            PeerName = "";
            if (Online) notice = null;
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Online = false;
            Leave();
            foreach (var request in requests) request.Callback.Dispose();
            requests.Clear();
            foreach (var subscription in subscriptions) subscription.Dispose();
            subscriptions.Clear();
            if (initialized) SteamAPI.Shutdown();
            initialized = false;
            if (active == this) active = null;
            Packet = null;
        }
    }
}
