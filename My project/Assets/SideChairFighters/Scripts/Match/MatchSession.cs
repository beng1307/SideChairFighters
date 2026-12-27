using System;
using System.IO;
using UnityEngine;

namespace SCF
{
    public enum Stage { Home, Lobby, Loading, Countdown, Fighting, Result }

    public sealed partial class MatchSession : IDisposable
    {
        public readonly ILink Link;
        public Stage Phase { get; private set; }
        public FightWorld World { get; private set; }
        public bool Connected { get; private set; }
        public bool Training { get; private set; }
        public bool Authority => Training || Link.IsHost;
        int localSide;
        public int Side => Training ? localSide : Link.IsHost ? 0 : 1;
        public SCF.Phase FighterPhase(int side) => Authority ? World.Fighter(side).Phase :
            (SCF.Phase)(poses?.States[side] ?? 0);
        public int Round { get; private set; }
        public int Winner { get; private set; } = -1;
        public readonly int[] Profiles = { 0, 1 };
        public readonly bool[] Ready = new bool[2];
        public readonly bool[] Votes = new bool[2];
        public event Action<string,int> Cue;
        public event Action<string> Feedback;
        public string Error { get; private set; }
        public int Countdown => Mathf.Max(0, Mathf.CeilToInt((startTick-Clock)/50f));
        public int Tick { get; private set; }
        public int BytesSent { get; private set; }
        public float RttMs { get; private set; }
        public double ReplyMs { get; private set; }
        public double VisibleMs { get; private set; }
        bool watching;
        int confirmedTick;
        public float PoseAge => poses == null ? 0 : Clock - poses.RenderTick;
        public int Hits { get; private set; }
        public int Attempts { get; private set; }
        public int LastAccepted { get; private set; }
        public int Snapshots { get; private set; }
        public int CueTick { get; private set; }
        public float DisplayedTick => Link.IsHost || poses==null ? Tick : poses.RenderTick;
        float Clock => Authority ? Tick : remoteTick + (float)(Now-syncAt)*50;
        static double Now => Time.realtimeSinceStartupAsDouble;
        readonly FightCatalog catalog;
        CommandGate gate;
        PoseBuffer poses;
        ulong session;
        double contact, helloAt, pingAt, syncAt, sentAt, loadingSince;
        float remoteTick;
        int startTick, serial, eventId, actionId;
        bool peer, receivedHello, receivedAck;

        public MatchSession(ILink link, FightCatalog catalog)
        {
            Link = link; this.catalog = catalog;
            Link.Packet += Receive;
        }

        public void Update()
        {
            Link.Pump();
            if (Training)
            {
                if (!Link.InRoom) return;
                // Accepting a real Steam invitation exits the local practice ring.
                ResetRoom();
            }
            if (session != Link.Session || peer != Link.HasPeer || (Phase!=Stage.Home)!=Link.InRoom)
            {
                bool lost = peer && Phase >= Stage.Loading;
                ResetRoom();
                if (lost) Error = "Partie abgebrochen. Verbindung getrennt.";
                else if (Link.InRoom) Error = null;
            }
            if (!peer || session == 0) return;
            if (Now - contact > 15 || (Phase == Stage.Loading && Now-loadingSince > 20))
            {
                Leave(); Error = "Zeitüberschreitung. Bitte erneut verbinden."; return;
            }
            if (!Connected && Now >= helloAt)
            {
                helloAt = Now+.7;
                Send(Message.Hello, w => { w.Write(DemoVersion.Build); w.Write(DemoVersion.Content); w.Write((byte)Side); });
            }
            if (Connected && Now >= pingAt)
            {
                pingAt=Now+.5;
                Send(Message.Ping, w=>w.Write(Now));
            }
            if (!Link.IsHost)
            {
                if (Phase == Stage.Countdown && Clock >= startTick) Go();
                poses?.Render(Clock);
            }
            // The input timestamp and the displayed frame are observed on the same PC.
            if (watching && Phase==Stage.Fighting && (Link.IsHost ? Tick>confirmedTick : poses.RenderTick>confirmedTick))
            {
                VisibleMs=(Now-sentAt)*1000;
                watching=false;
            }
        }

        public void Fixed()
        {
            Tick++;
            if (!Authority || World == null || (!Training && !peer)) return;
            if (Phase == Stage.Countdown && Tick >= startTick) Go();
            if (Phase == Stage.Loading) { World.Tick(); return; }
            World.Tick();
            if (!Training && (Tick & 1)==0) Send(Message.Pose, w=>poses.Write(w,World,Tick),false);
            if (Phase == Stage.Fighting && World.Winner >= 0)
            {
                Finish(World.Winner);
                Send(Message.Result, w=>w.Write((byte)Winner));
            }
        }
        void Go()
        {
            Phase=Stage.Fighting;
            if (!Training) Link.SetPhase("fight");
            CueTick=startTick;
            Cue?.Invoke("bell",0);
        }
        void Finish(int winner)
        {
            Winner=winner; Phase=Stage.Result;
            if (!Training) Link.SetPhase("result");
        }
        void ResetRoom()
        {
            Training=false; localSide=0;
            peer=Link.HasPeer; session=Link.Session;
            contact=Now; helloAt=pingAt=0; Round=0;
            receivedHello=receivedAck=Connected=false;
            if (!Link.InRoom || !Link.IsHost) Profiles[0]=0;
            Profiles[1]=1;
            ResetWorld();
            Phase=Link.InRoom ? Stage.Lobby : Stage.Home;
            if (Link.IsHost) Link.SetPhase("lobby");
        }
        void ResetWorld()
        {
            if (World!=null)
            {
                World.Cue -= BroadcastCue;
                World.Dispose(); World=null;
            }
            poses=null; watching=false;
            Winner=-1;
            for (int i=0;i<2;i++) Ready[i]=Votes[i]=false;
            Hits=Attempts=LastAccepted=Snapshots=serial=eventId=actionId=0;
        }
        public void OpenTraining()
        {
            if (Phase!=Stage.Home || Link.InRoom || Link.Busy) return;
            Training=true; localSide=0; Error=null;
            Phase=Stage.Lobby;
        }
        public void SwapSide()
        {
            if (Training && Phase==Stage.Fighting) localSide=1-localSide;
        }
        public void CycleTrainingFighter(int side)
        {
            if (Training && Phase==Stage.Lobby && (uint)side<2)
                Profiles[side]=(Profiles[side]+1)%catalog.Names.Length;
        }
        void Load(int round)
        {
            ResetWorld(); Round=round; Phase=Stage.Loading; loadingSince=Now;

            gate=new CommandGate(catalog.MoveIds);
            World=new FightWorld(catalog, Authority, Profiles[0], Profiles[1]);
            if (Training)
            {
                World.Cue+=BroadcastCue;
                startTick=Tick+100;
                Phase=Stage.Countdown;
                return;
            }
            Link.SetPhase("loading");
            poses=new PoseBuffer(World);
            if (Link.IsHost)
            {
                World.Cue+=BroadcastCue;
                Send(Message.Load, w=>{w.Write((byte)Profiles[0]);w.Write((byte)Profiles[1]);});
            }
            else Send(Message.Loaded,w=>{w.Write((byte)Profiles[0]);w.Write((byte)Profiles[1]);});
        }
        public void Choose(int id)
        {
            if (Phase!=Stage.Lobby || id<0 || id>=catalog.Names.Length) return;
            if (Link.IsHost) { Profiles[0]=id; Ready[0]=false; Seats(); }
            else if (Connected) Send(Message.Choice,w=>w.Write((byte)id));
        }
        public void ToggleReady()
        {
            if (Training && Phase==Stage.Lobby) { Load(Round+1); return; }
            if (Phase!=Stage.Lobby || !Connected) return;
            if (Link.IsHost) SetReady(0,!Ready[0]);
            else Send(Message.Ready, w=>{ w.Write((byte)Profiles[1]); w.Write(!Ready[1]); });
        }
        void SetReady(int side, bool value)
        {
            Ready[side]=value;
            Seats();
            if (Ready[0] && Ready[1]) Load(Round+1);
        }
        void Seats()
        {
            if (Connected) Send(Message.Seats,w=>{
                for (int i=0;i<2;i++) {w.Write((byte)Profiles[i]); w.Write(Ready[i]); w.Write(Votes[i]);}
            });
        }
        public void Rematch()
        {
            if (Phase!=Stage.Result) return;
            if (Training) Load(Round+1);
            else if (Link.IsHost) Vote(0);
            else Send(Message.Rematch);
        }
        void Vote(int side)
        {
            Votes[side]=true; Seats();
            if (Votes[0] && Votes[1]) Load(Round+1);
        }
        public void ToLobby()
        {
            if (Phase!=Stage.Result) return;
            Send(Message.Lobby);
            if (Authority) Return();
        }
        void Return()
        {
            ResetWorld();
            Phase=Stage.Lobby; if (!Training) Link.SetPhase("lobby");
            if (Link.IsHost) Seats();
        }

        public void Submit(string id)
        {
            if (Phase!=Stage.Fighting || id == null) return;
            int input = Mathf.RoundToInt(Clock);
            sentAt=Now; serial++; watching=false;
            if (Authority) TryAction(Side,serial,input,id);
            else Send(Message.Move,w=>{ w.Write(serial); w.Write(input); w.Write(id); });
        }
        void TryAction(int side,int seq,int input,string id)
        {
            string reason=gate.Check(side,seq,input,Tick,id,Phase==Stage.Fighting);
            if (reason==null) reason=World.TryMove(side,id);
            int action=reason==null ? ++actionId : 0;
            if (action>0) Attempts++;
            if (side==0 || Training) Reply(seq,action,reason,Tick);
            else Send(Message.Reply,w=>{w.Write(seq);w.Write(action);w.Write(reason??"");w.Write(Tick);});
        }
        void Reply(int seq,int action,string reason,int acceptedAt)
        {
            if (seq!=serial) return;
            ReplyMs=(Now-sentAt)*1000;
            if (action>0) { LastAccepted=action; confirmedTick=acceptedAt; watching=true; }
            else Feedback?.Invoke(reason);
        }
        void BroadcastCue(string kind,int side)
        {
            if (kind=="hit") Hits++;
            CueTick=Tick;
            Cue?.Invoke(kind,side);
            Send(Message.Cue,w=>{w.Write(++eventId);w.Write(kind);w.Write((byte)side);w.Write(Tick);});
        }
        public void Leave() { if (!Training) Link.Leave(); ResetRoom(); Error=null; }
        public void Dispose()
        {
            Link.Packet-=Receive;
            ResetWorld();
            Link.Dispose();
        }
    }
}
