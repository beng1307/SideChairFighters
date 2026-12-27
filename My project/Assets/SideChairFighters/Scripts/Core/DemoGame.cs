using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SCF
{
    [DisallowMultipleComponent]
    public sealed class DemoGame : MonoBehaviour
    {
        public FightCatalog catalog;
        public TextAsset language, englishLanguage;
        public Arena arena;
        public string contentVersion="ring-1";
        public MatchSession Match { get; private set; }
        public VoiceInput Mic { get; private set; }
        bool developer;
        public bool Developer => developer || Match.Training;
        public bool ShowStats { get; private set; }
        public bool ShowShapes { get; private set; }
        public bool ShowControls { get; private set; }=true;
        public string LastVoice { get; private set; }
        public string Notice { get; private set; }
        public float NoticeUntil { get; private set; }
        public string Impact { get; private set; }
        public float FlashUntil { get; private set; }
        public int FlashSide { get; private set; }
        public float ResultTime { get; private set; }
        readonly Queue<(string cue,int side,int tick,float expire)> effects = new Queue<(string,int,int,float)>();
        public static readonly string[] Actions={"punch.quick","punch.heavy","kick.front","grab.short","grab.release","guard.high","step.in","step.out",
            "step.left","step.right","step.in_left","step.in_right","step.out_left","step.out_right","move.circle","move.face","move.stop"};
        static readonly string[] German={"Gerade","Haken","Frontkick","Greifen","Lösen","Deckung","Vorwärts","Zurück",
            "Links","Rechts","Vor links","Vor rechts","Zurück links","Zurück rechts","Umkreisen","Ausrichten","Stopp"};
        GermanCommands parser;
        RingSound sounds;
        DemoMenu menu;
        FightWorld preview;
        int left=-1, right=-1;
        Stage previous;
        bool check, photo, lobbyCheck;
        float age, stepAt;
        string pendingStep;
        const float ChordTime=.085f;
        PlayerProbe probe;

        static bool Flag(string name) => Array.IndexOf(Environment.GetCommandLineArgs(),name)>=0;
        void Awake()
        {
            Application.runInBackground=true;
            Application.targetFrameRate=90;
            QualitySettings.vSyncCount=0;
            AudioListener.volume=PlayerPrefs.GetFloat("SCF.Volume",.62f);
            DemoVersion.Content=contentVersion;
            parser=new GermanCommands(language,englishLanguage);
            bool local=Flag("-scf-host") || Flag("-scf-guest");
            developer=local || Flag("-scf-dev");
            ILink link=local ? (ILink)new LoopbackLink(Flag("-scf-noise")) : new SteamLink();
            Match=new MatchSession(link,catalog);
            Mic=gameObject.AddComponent<VoiceInput>();
            Mic.Configure(parser);
            Mic.Recognized+=Parse;
            sounds=new RingSound(gameObject);
            Match.Cue+=ScheduleEffect;
            Match.Feedback+=Tell;
            menu=new DemoMenu(this);
            if (Flag("-scf-host")) link.Create();
            else if (Flag("-scf-guest")) link.Join("LOCAL");
            if (local && Flag("-scf-probe"))
            {
                probe=new PlayerProbe(this,Flag("-scf-photo"));
                ShowControls=false;
            }
            check=Flag("-scf-check");
            lobbyCheck=check && Flag("-scf-lobbycheck") && !local;
            photo=Flag("-scf-photo") && probe==null;
            Preview();
        }

        public void Tell(string label)
        {
            Notice=label;
            NoticeUntil=Time.unscaledTime+2.25f;
        }
        public void Parse(string text)
        {
            if (Match.Phase!=Stage.Fighting && !menu.Testing) return;
            LastVoice=parser.Parse(text);
            Command(LastVoice);
        }
        void Command(string move)
        {
            if (string.IsNullOrEmpty(move)) { Tell("Nicht verstanden"); return; }
            int i=Array.IndexOf(Actions,move);
            Tell(i<0 ? move : German[i]);
            if (Match.Phase==Stage.Fighting && !menu.Testing) Match.Submit(move);
        }
        public void ResetInput()
        {
            NoticeUntil=0; FlashUntil=0; LastVoice=pendingStep=null; Mic.Flush();
        }
        // Confirmations can arrive before the matching pose is displayed on the guest.
        void ScheduleEffect(string cue,int side)
        {
            if (cue=="bell" || Match.Authority) Effect(cue,side);
            else if (effects.Count<16) effects.Enqueue((cue,side,Match.CueTick,Time.unscaledTime+.25f));
        }

        void Effect(string cue,int side)
        {
            sounds.Play(cue);
            Impact=cue switch
            {
                "hit"=>"Treffer!", "miss"=>"Daneben", "block"=>"Geblockt!", "grab"=>"Festgehalten",
                "release"=>"Frei!", "ko"=>"K. o.", "fall"=>"Am Boden", "bell"=>"Los!", _=>""
            };
            FlashSide=side; FlashUntil=Time.unscaledTime+.55f;
        }

        void Preview()
        {
            if (Match.World!=null)
            {
                preview?.Dispose(); preview=null; return;
            }
            int a=Match.Profiles[0], b=Match.Profiles[1];
            if (preview!=null && left==a && right==b) return;
            preview?.Dispose();
            preview=new FightWorld(catalog,false,left=a,right=b);
        }
        void Update()
        {
            Match.Update();
            if (Match.Phase!=previous)
            {
                previous=Match.Phase;
                LastVoice=pendingStep=null;
                if (previous==Stage.Home) { ShowStats=ShowShapes=false; ShowControls=probe==null; }
                menu.Reset();
                Mic.Flush();
                NoticeUntil=0;
                if (previous==Stage.Result) ResultTime=Time.unscaledTime;
                else if (previous!=Stage.Fighting) { effects.Clear(); FlashUntil=0; }
            }
            while (effects.Count>0 && (effects.Peek().tick<=Match.DisplayedTick || Time.unscaledTime>=effects.Peek().expire))
            {
                var effect=effects.Dequeue();
                Effect(effect.cue,effect.side);
            }
            Preview();
            if (preview!=null)
            {
                preview.Preview(Time.unscaledTime);
                Present(0); Present(1);
            }
            menu.Keys();
            if (Developer && Match.Phase==Stage.Fighting && menu.AcceptKeys && Keyboard.current!=null)
                DebugKeys(Keyboard.current);
            else pendingStep=null;
            probe?.Update();
            age+=Mathf.Min(.05f,Time.unscaledDeltaTime);
            if (photo && age>4)
            {
                ScreenCapture.CaptureScreenshot(System.IO.Path.GetFullPath("SCF-Menu.png"));
                photo=false;
            }
            if (lobbyCheck && age>5)
            {
                lobbyCheck=false;
                if (Match.Link.Online && !Match.Link.Busy && !Match.Link.InRoom) Match.Link.Create();
            }
            if (check && age>6 && (!Match.Link.Busy || age>22))
            {
                check=false;
                try
                {
                    if (Flag("-scf-lobbycheck"))
                        Debug.Log("SCF PRIVATE LOBBY "+(Match.Link.IsHost && SteamLobby.TryCode(Match.Link.Code,out _) && Match.Link.Session!=0));
                    Debug.Log("SCF CHECK "+DemoVersion.Build+" "+DemoVersion.Content+" · "+Match.Link.Status+" · "+VoiceFiles.SmokeTest(Application.streamingAssetsPath,parser));
                    Application.Quit(0);
                }
                catch(Exception e) { Debug.LogException(e); Application.Quit(2); }
            }
        }
        // Preview points are reset by Preview each frame. Never touch the live rig here.
        void Present(int side)
        {
            var bones=preview.Bones(side);
            int sign=side==0 ? 1 : -1;
            var center=bones[0].position;
            center.y=0;
            var angle=Quaternion.Euler(0,sign*58,0);
            foreach (var bone in bones)
                bone.SetPositionAndRotation(angle*(bone.position-center)-Vector3.right*(sign*.98f),angle*bone.rotation);
        }
        void DebugKeys(Keyboard keyboard)
        {
            if (keyboard.f1Key.wasPressedThisFrame) ShowControls=!ShowControls;
            if (keyboard.f2Key.wasPressedThisFrame) ShowStats=!ShowStats;
            if (keyboard.f3Key.wasPressedThisFrame && Match.Authority) ShowShapes=!ShowShapes;
            if (Match.Training && keyboard.tabKey.wasPressedThisFrame)
            {
                ResetInput();
                Match.SwapSide();
                Tell(Match.Side==0 ? "Rot" : "Blau");
            }
            for (int i=0;i<8;i++)
                if (keyboard[(Key)((int)Key.Digit1+i)].wasPressedThisFrame) Command(Actions[i]);
            if (keyboard.qKey.wasPressedThisFrame) Command("move.circle");
            if (keyboard.eKey.wasPressedThisFrame) Command("move.face");
            if (keyboard.xKey.wasPressedThisFrame) { pendingStep=null; Command("move.stop"); return; }
            bool Press(Key k) => keyboard[k].wasPressedThisFrame;
            int Held(Key k) => keyboard[k].isPressed ? 1 : 0;
            if (Press(Key.W) || Press(Key.S) || Press(Key.A) || Press(Key.D))
            {
                int forward=Held(Key.W)-Held(Key.S), left=Held(Key.A)-Held(Key.D);
                // Treat nearly simultaneous key-downs as one diagonal command.
                pendingStep=StepId(forward,left);
                stepAt=Time.unscaledTime+(forward*left==0 ? ChordTime : 0);
            }
            if (pendingStep!=null && Time.unscaledTime>=stepAt)
            {
                Command(pendingStep);
                pendingStep=null;
            }
        }
        public static string StepId(int forward,int left)
        {
            if (forward==0) return left==0 ? "move.stop" : left>0 ? "step.left" : "step.right";
            if (forward>0) return left==0 ? "step.in" : left>0 ? "step.in_left" : "step.in_right";
            return left==0 ? "step.out" : left>0 ? "step.out_left" : "step.out_right";
        }

        void LateUpdate()
        {
            arena.Frame(Match.World??preview, Match.Phase==Stage.Home, Match.Phase==Stage.Lobby,
                Match.Phase==Stage.Result && Time.unscaledTime-ResultTime>.92f);
        }
        void FixedUpdate() => Match?.Fixed();
        void OnGUI() => menu?.Draw();
        void OnDestroy()
        {
            if (Mic) Mic.Recognized-=Parse;
            preview?.Dispose();
            Match?.Dispose();
        }
    }
}
