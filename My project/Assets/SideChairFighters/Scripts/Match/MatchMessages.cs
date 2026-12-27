using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace SCF
{
    public sealed partial class MatchSession
    {
        double rateWindow;
        int count, actions;
        void Send(Message op, Action<BinaryWriter> payload=null, bool reliable=true)
        {
            if (!peer || !Link.HasPeer || Link.Session != session) return;
            var bytes=Protocol.Pack(op,session,Round,payload);
            BytesSent+=bytes.Length;
            Link.Send(bytes,reliable);
        }

        void Sync(int tick)
        {
            if (Link.IsHost) return;
            remoteTick=tick+RttMs*.025f;
            syncAt=Now;
        }
        void Receive(byte[] bytes)
        {
            if (!peer || !Link.HasPeer || Link.Session != session || bytes==null) return;
            if (Now - rateWindow >= 1) { count=actions=0; rateWindow=Now; }
            if (++count>128) return;
            try
            {
                using var r=new BinaryReader(new MemoryStream(bytes),new UTF8Encoding(false,true));
                if (!Protocol.Header(r,session,out var op,out int round)) return;
                if (round<Round) return;
                if (op==Message.Hello || op==Message.Ack)
                {
                    if (op==Message.Hello)
                    {
                        string build=Protocol.Text(r), content=Protocol.Text(r);
                        int other=r.ReadByte(); Protocol.End(r);
                        if (other!=1-Side || build!=DemoVersion.Build || content!=DemoVersion.Content)
                        {
                            Leave(); Error="Version oder Spielinhalte stimmen nicht überein."; return;
                        }
                        receivedHello=true;
                        Send(Message.Ack,w=>w.Write(Tick));
                    }
                    else
                    {
                        int tick=r.ReadInt32(); Protocol.End(r);
                        Sync(tick); receivedAck=true;
                    }
                    contact=Now;
                    if (!Connected && receivedAck && receivedHello)
                    {
                        Connected=true;
                        if (Link.IsHost) Seats();
                    }
                    return;
                }
                if (!Connected) return;
                if (op==Message.Ping)
                {
                    double time=r.ReadDouble(); Protocol.End(r);
                    Send(Message.Pong,w=>{w.Write(time); w.Write(Tick);});
                    contact=Now; return;
                }
                if (op==Message.Pong)
                {
                    double elapsed=Now-r.ReadDouble();
                    int tick=r.ReadInt32(); Protocol.End(r);
                    if (!(elapsed>=0 && elapsed<10)) return;
                    RttMs=(float)elapsed*1000; Sync(tick); contact=Now; return;
                }
                if (op==Message.Load && !Link.IsHost && round==Round+1 && (Phase==Stage.Lobby || Phase==Stage.Result))
                {
                    int a=r.ReadByte(), b=r.ReadByte(); Protocol.End(r);
                    if (a>=3 || b>=3) return;
                    Profiles[0]=a; Profiles[1]=b; Load(round);
                    return;
                }
                if (round!=Round) return;
                if (op==Message.Lobby && Phase==Stage.Result)
                {
                    Protocol.End(r);
                    if (Link.IsHost) ToLobby(); else Return();
                }
                else if (Link.IsHost) FromGuest(op,r);
                else FromHost(op,r);
            }
            catch(Exception e) when (e is IOException || e is InvalidDataException || e is FormatException || e is DecoderFallbackException)
            { /* Ignore incomplete frames before applying any state. */ }
        }

        void FromGuest(Message op,BinaryReader r)
        {
            switch(op)
            {
                case Message.Choice when Phase==Stage.Lobby:
                    int profile=r.ReadByte(); Protocol.End(r);
                    if (profile>=3) return;
                    Profiles[1]=profile; Ready[1]=false; Seats();
                    break;
                case Message.Ready when Phase==Stage.Lobby:
                    int id=r.ReadByte(), ready=r.ReadByte(); Protocol.End(r);
                    if (Profiles[1]==id && ready<=1) SetReady(1,ready==1);
                    break;
                case Message.Loaded when Phase==Stage.Loading:
                    int a=r.ReadByte(), b=r.ReadByte(); Protocol.End(r);
                    if (Profiles[0]!=a || Profiles[1]!=b) return;
                    startTick=Tick+160;
                    Phase=Stage.Countdown;
                    Send(Message.Start,w=>{w.Write(startTick); w.Write(Tick);});
                    break;
                case Message.Move when Phase==Stage.Fighting && ++actions<=12:
                    int seq=r.ReadInt32(), tick=r.ReadInt32(); string move=Protocol.Text(r,32); Protocol.End(r);
                    TryAction(1,seq,tick,move);
                    break;
                case Message.Rematch when Phase==Stage.Result:
                    Protocol.End(r); Vote(1);
                    break;
            }
        }

        void FromHost(Message op,BinaryReader r)
        {
            switch(op)
            {
                case Message.Seats when Phase==Stage.Lobby || Phase==Stage.Result:
                    var seats=r.ReadBytes(6); Protocol.End(r);
                    if (seats.Length!=6 || seats[0]>=3 || seats[3]>=3) return;
                    for (int i=0;i<2;i++)
                    {
                        Profiles[i]=seats[i*3];
                        Ready[i]=seats[i*3+1]==1; Votes[i]=seats[i*3+2]==1;
                    }
                    break;
                case Message.Start when Phase==Stage.Loading:
                    int start=r.ReadInt32(), tick=r.ReadInt32(); Protocol.End(r);
                    if (start-tick!=160) return;
                    startTick=start; Sync(tick); Phase=Stage.Countdown;
                    break;
                case Message.Pose when Phase>=Stage.Countdown:
                    var last=poses.Latest;
                    poses.Read(r);
                    if (poses.Latest>last) Snapshots++;
                    break;
                case Message.Reply when Phase==Stage.Fighting:
                    int seq=r.ReadInt32(), action=r.ReadInt32(); string reason=Protocol.Text(r); int acceptedAt=r.ReadInt32(); Protocol.End(r);
                    Reply(seq,action,reason,acceptedAt);
                    break;
                case Message.Cue when Phase==Stage.Fighting || Phase==Stage.Countdown:
                    int index=r.ReadInt32(); string cue=Protocol.Text(r,16); int side=r.ReadByte(), cueTick=r.ReadInt32(); Protocol.End(r);
                    if (index<=eventId || side>1 || cueTick<0) return;
                    CueTick=cueTick;
                    eventId=index;
                    if (cue=="hit") Hits++;
                    Cue?.Invoke(cue,side);
                    break;
                case Message.Result when Phase==Stage.Fighting || Phase==Stage.Countdown:
                    int winner=r.ReadByte(); Protocol.End(r);
                    if (winner<=2) Finish(winner);
                    break;
            }
        }
    }
}
