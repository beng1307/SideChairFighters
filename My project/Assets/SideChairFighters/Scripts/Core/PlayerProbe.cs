using UnityEngine;

namespace SCF
{
    // Activated only by explicit loopback automation arguments, never on a Steam connection.
    sealed class PlayerProbe
    {
        readonly DemoGame game;
        readonly MatchSession match;
        readonly bool host;
        readonly bool pictures;
        float time, next, started, firstHit, age, statusAt;
        int step, samples;
        bool done;
        public PlayerProbe(DemoGame game,bool pictures)
        {
            this.game=game; match=game.Match; host=match.Link.IsHost; this.pictures=pictures;
        }
        void Photo(string label)
        {
            if (pictures && !Application.isBatchMode)
                ScreenCapture.CaptureScreenshot(System.IO.Path.GetFullPath("SCF-"+label+".png"));
        }
        public void Update()
        {
            if (done) return;
            time+=Time.unscaledDeltaTime;
            if (time>=statusAt)
            {
                statusAt=time+5;
                Debug.Log($"SCF TRACE stage={match.Phase} round={match.Round} connected={match.Connected} tries={match.Attempts} hits={match.Hits} poses={match.Snapshots} sent={match.BytesSent}");
            }
            if (time>75) { End(false); return; }
            if (time>3.7f && match.Phase==Stage.Lobby && match.Connected && !match.Ready[match.Side] && time>next)
            {
                next=time+.5f;
                Photo("Lobby");
                match.ToggleReady();
            }
            if (match.Phase==Stage.Fighting && match.Round==1)
            {
                if (started==0) { started=time; Photo("Start"); }
                if (match.Hits>0 && firstHit==0) { firstHit=time-started; Photo("Fight"); }
                if (match.Side==1)
                {
                    age+=match.PoseAge; samples++;
                    if (time>next)
                    {
                        var id=step switch
                        {
                            0=>"punch.quick", 1=>"move.circle", 2=>"step.right",
                            _=>step%2==1 ? "step.in" : "punch.heavy"
                        };
                        if (step==2) Photo("Circle");
                        if (step==3) Photo("Side");
                        game.Match.Submit(id);
                        next=time+(step==1 ? 1.85f : step%2==0 ? 1.32f : .61f);
                        ++step;
                    }
                }
            }
            if (match.Phase==Stage.Result && Time.unscaledTime-game.ResultTime>1.8f)
            {
                if (!voted) { Photo("Result"); Report(); match.Rematch(); voted=true; }
            }
            if (voted && match.Round==0 && completedAt>0) { End(true); return; }
            if (match.Round==2 && match.Phase==Stage.Fighting)
            {
                if (completedAt==0) completedAt=time;
                if (time-completedAt>(match.Side==0 ? 1.15f : .45f)) End(true);
            }
        }
        float completedAt;
        bool voted;
        void Report()
        {
            Debug.Log($"SCF ROUND winner={match.Winner} hits={match.Hits} firstHit={firstHit:F2}s snapshots={match.Snapshots} attempts={match.Attempts}");
        }
        void End(bool ok)
        {
            done=true;
            var link=(LoopbackLink)match.Link;
            Debug.Log($"SCF PROBE success={ok} side={(host?0:1)} RTT={match.RttMs:F1}ms reply={match.ReplyMs:F1}ms visible={match.VisibleMs:F1}ms time={time:F2}s sent={match.BytesSent} dropped={link.Dropped} avgPoseAge={age*20/Mathf.Max(1,samples):F1}ms");
            Application.Quit(ok?0:3);
        }
    }
}
