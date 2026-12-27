using UnityEngine;
using UnityEngine.InputSystem;
using System;

namespace SCF
{
    // One persistent view. It holds no match authority and never sees the other player's utterances.
    public sealed class DemoMenu
    {
        enum Panel { Main, Audio, Settings, Join, Escape, Confirm }
        readonly DemoGame game;
        MatchSession M => game.Match;
        VoiceInput Mic => game.Mic;
        ILink Link => M.Link;
        Panel panel;
        string code="", typed="";
        GUIStyle style, field;
        Font display, regular;
        bool clearFocus;
        float lockUntil;
        string[] names;
        public bool Testing => panel==Panel.Audio;
        public bool Editing { get; private set; }

        static readonly Color Ink=Tint("101728"), Card=Tint("1D2841"), Button=Tint("304262"),
            Paper=Tint("F6F5E9"), Gold=Tint("FFCE3D"), Muted=Tint("C2CFE7"), Red=Tint("EB4652"),
            Blue=Tint("316CF4"), Aqua=Tint("67E9CB");
        static Color Tint(string value) { ColorUtility.TryParseHtmlString("#"+value,out var c); return c; }
        public DemoMenu(DemoGame game) { this.game=game; names=game.catalog.Names; }
        public void Reset()
        {
            panel=Panel.Main; typed=""; clearFocus=true; Editing=false;
        }
        void Show(Panel value)
        {
            Reset(); panel=value;
            game.ResetInput();
        }
        public void Keys()
        {
            if (Keyboard.current==null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
            if (Link.Busy) { M.Leave(); Reset(); }
            else if (panel!=Panel.Main) Show(Panel.Main);
            else if (M.Phase>=Stage.Loading) Show(Panel.Escape);
            else if (M.Phase==Stage.Lobby) Show(Panel.Confirm);
        }
        void Init()
        {
            if (style!=null) return;
            display=Font.CreateDynamicFontFromOSFont(new[]{"Arial Black","Segoe UI Black","Arial"},52);
            regular=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Arial"},22);
            style=new GUIStyle(GUI.skin.label) {richText=false,wordWrap=false,padding=new RectOffset(0,0,0,0)};
            field=new GUIStyle(GUI.skin.textField) {font=regular,fontSize=22,alignment=TextAnchor.MiddleLeft,
                padding=new RectOffset(12,10,4,4)};
            field.normal.textColor=field.focused.textColor=Paper;
        }
        static void Box(float x,float y,float w,float h,Color color)
        {
            GUI.color=color;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void Text(float x,float y,float w,float h,string label,int size,Color color,bool title=false,bool center=false,bool wrap=false)
        {
            style.font=title ? display : regular;
            style.fontSize=size;
            style.fontStyle=title ? FontStyle.Bold : FontStyle.Normal;
            style.normal.textColor=color;
            style.alignment=center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            style.wordWrap=wrap;
            style.clipping=TextClipping.Clip;
            GUI.Label(new Rect(x,y,w,h),label??"",style);
        }
        bool Press(float x,float y,float w,string label,bool primary=false,bool enabled=true,float height=48)
        {
            var rect=new Rect(x,y,w,height);
            bool hover=rect.Contains(Event.current.mousePosition);
            bool allowed=enabled && Time.unscaledTime>=lockUntil;
            var bg=enabled ? primary ? Gold : Button : Card;
            if (allowed && hover) bg=primary ? Paper : Tint("415D85");
            Box(x,y+3,w,height,Ink);
            Box(x,y,w,height,bg);
            if (allowed && hover) Box(x,y,5,height,primary ? Red : Gold);
            Text(x+6,y,w-12,height,label,19,!enabled?Muted:primary?Ink:Paper,true,true);
            if (GUI.Button(rect,GUIContent.none,GUIStyle.none) && allowed)
            {
                lockUntil=Time.unscaledTime+.14f;
                return true;
            }
            return false;
        }
        void Plate(float x,float y,float w,float h,Color edge)
        {
            Box(x+5,y+6,w,h,new Color(0,0,.08f,.32f));
            Box(x,y,w,h,Ink); Box(x,y,w,5,edge);
        }

        public void Draw()
        {
            Init();
            var old=GUI.matrix;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            if (clearFocus) { GUI.FocusControl(null); clearFocus=false; }
            if (panel==Panel.Main)
            {
                if (M.Phase==Stage.Home) Home();
                else if (M.Phase==Stage.Lobby) Lobby();
                else Battle();
            }
            else Modal();
            if ((M.Phase<=Stage.Lobby && panel==Panel.Main) || panel==Panel.Join)
            {
                Box(0,665,1280,55,Ink);
                string status=Link.Busy ? "Steam-Anfrage läuft …" : (M.Error==null ? Link.Status : M.Error+"  "+Link.Status);
                Text(30,666,970,52,status,18,M.Error!=null ? Gold : Muted,false,false,true);
                Text(1040,666,220,52,DemoVersion.Build,17,Paper,true,true);
            }
            if (game.Developer) Dev();
            if (game.NoticeUntil>Time.unscaledTime)
            {
                Box(450,4,380,46,Ink);
                Text(450,4,380,46,game.Notice,21,Gold,true,true);
            }
            GUI.matrix=old;
        }
        void Home()
        {
            Plate(48,52,468,562,Gold);
            Box(78,83,10,18,Red); Box(92,83,10,18,Blue);
            Text(114,76,362,31,"FREUNDESDUELL    /    1 GEGEN 1",15,Muted,true);
            Text(74,108,430,77,"SIDE CHAIR",54,Paper,true);
            Text(74,167,430,84,"FIGHTERS",65,Gold,true);
            Text(80,254,422,34,"Zwei Stimmen. Ein Ring.",22,Paper);
            bool available=Link.Online && !Link.Busy;
            if (Press(80,310,404,Link.Busy?"Anfrage abbrechen":"Freundesrunde erstellen",true,Link.Busy||available))
            {
                if (Link.Busy) M.Leave(); else Link.Create();
            }
            if (Press(80,371,404,"Mit Code beitreten",false,available)) Show(Panel.Join);
            if (Press(80,432,404,"Mikrofon testen")) Show(Panel.Audio);
            if (Press(80,493,404,"Einstellungen")) Show(Panel.Settings);
            if (Press(80,554,404,"Beenden",false,true,37)) Application.Quit();
            Box(730,587,428,50,Ink);
            Text(730,587,428,50,Mic.Active ? Mic.Status : "Headset aufsetzen und Mikrofon testen",19,Aqua,false,true);
        }
        void Lobby()
        {
            Plate(350,30,580,105,Gold);
            Text(360,39,560,39,M.Connected?"VERBUNDEN":Link.HasPeer?"VERBINDUNGSAUFBAU":"WARTE AUF FREUND",21,Aqua,true,true);
            Text(362,75,320,43,Link.Code,20,Paper,false,true);
            if (Press(690,74,216,"Code kopieren",false,true,39))
            { GUIUtility.systemCopyBuffer=Link.Code; game.Tell("Code kopiert"); }
            for (int i=0;i<2;++i)
            {
                bool me=M.Side==i;
                float x=i==0 ? 32 : 956;
                Plate(x,208,292,242,i==0?Red:Blue);
                string who=me ? Link.LocalName : Link.HasPeer ? Link.PeerName : "Platz frei";
                Text(x+14,222,264,32,(i==0?"ROT":"BLAU")+(me?"   /   DU":""),16,Muted,true,true);
                Text(x+14,256,264,42,who,21,Paper,true,true);
                Text(x+14,305,264,48,names[M.Profiles[i]],30,Gold,true,true);
                if (me)
                {
                    if (Press(x+20,361,252,"Figur wechseln",false,Link.IsHost || M.Connected,40)) M.Choose((M.Profiles[i]+1)%3);
                }
                Text(x+12,406,268,35,M.Ready[i]?"BEREIT":me||Link.HasPeer?"Nicht bereit":"",17,M.Ready[i]?Aqua:Muted,true,true);
            }
            if (Link.IsHost && !Link.HasPeer && Press(478,485,324,"Freund einladen",true)) Link.Invite();
            Plate(58,551,1164,94,Gold);
            if (Press(85,575,180,"Verlassen")) Show(Panel.Confirm);
            if (Press(281,575,237,"Mikrofon testen")) Show(Panel.Audio);
            Meter(539,570,296);
            if (Press(857,575,336,M.Ready[M.Side]?"Doch nicht bereit":"Bereit",true,M.Connected)) M.ToggleReady();
        }
        void Battle()
        {
            if (M.Phase==Stage.Result && Time.unscaledTime-game.ResultTime>=1.55f)
            {
                Plate(333,21,614,265,Gold);
                string winner=M.Winner==2?"Unentschieden":M.Winner==0?"Rot gewinnt!":"Blau gewinnt!";
                Text(350,35,580,65,winner,42,Paper,true,true);
                string prompt=M.Votes[M.Side]?"Warte auf Zustimmung …":M.Votes[1-M.Side]?"Dein Gegenüber will Revanche!":"Lust auf noch eine Runde?";
                Text(350,101,580,39,prompt,21,Aqua,false,true);
                if (Press(360,153,560,"Revanche",true,!M.Votes[M.Side])) M.Rematch();
                if (Press(360,215,272,"Zur Lobby")) M.ToLobby();
                if (Press(648,215,272,"Hauptmenü")) M.Leave();
                return;
            }
            for (int i=0;i<2;i++)
            {
                float x=i==0 ? 28 : 950;
                Plate(x,25,302,59,i==0?Red:Blue);
                Text(x+16,31,270,47,(M.Side==i?"DU   /   ":"")+names[M.Profiles[i]],21,Paper,true,true);
            }
            if (M.Phase==Stage.Loading || M.Phase==Stage.Countdown || game.FlashUntil>Time.unscaledTime)
            {
                string signal=M.Phase==Stage.Loading?"Ring wird geladen …":M.Phase==Stage.Countdown?Mathf.Min(3,Mathf.Max(1,M.Countdown)).ToString():game.Impact;
                Box(403,54,474,64,Ink);
                Text(403,54,474,64,signal,32,Gold,true,true);
            }
            if (game.FlashUntil-Time.unscaledTime>.41f && game.Impact=="Treffer!")
                Box(game.FlashSide==0?0:1256,0,24,720,Gold);
            Plate(29,622,400,79,Card);
            Meter(51,636,358);
            if (Press(1013,645,237,"Esc   /   Optionen")) Show(Panel.Escape);
        }
        void Meter(float x,float y,float width)
        {
            Text(x,y,width,35,Mic.Status,17,Mic.Active?Aqua:Muted,false,true,true);
            Box(x,y+42,width,8,Button);
            Box(x,y+42,width*Mathf.Clamp01(Mic.Level),8,Mic.Level>=.98f?Red:Aqua);
        }
        void Modal()
        {
            Box(-1000,-1000,3280,2720,new Color(.02f,.06f,.13f,.61f));
            Plate(311,75,658,562,Gold);
            string title=panel switch { Panel.Join=>"Mit Code beitreten", Panel.Settings=>"Einstellungen",
                Panel.Audio=>"Mikrofon testen", Panel.Confirm=>"Runde verlassen?", _=>"Die Runde läuft weiter" };
            Text(330,103,620,66,title,34,Paper,true,true);
            if (panel==Panel.Audio || panel==Panel.Settings)
            {
                Text(348,177,584,58,Mic.Device,20,Muted,false,true,true);
                if (Press(350,244,277,"Gerät wechseln",false,Mic.Devices.Length>1))
                    Mic.Select(Mic.Devices[(Array.IndexOf(Mic.Devices,Mic.Device)+1)%Mic.Devices.Length]);
                if (Press(643,244,287,Mic.Active?"Stummschalten":"Aktivieren",true)) Mic.Active=!Mic.Active;
                Meter(350,308,580);
                if (Press(350,375,580,Mic.PushToTalk?"Sprechtaste halten   /   Leertaste":"Freies Zurufen")) Mic.PushToTalk=!Mic.PushToTalk;
                if (panel==Panel.Settings)
                {
                    Text(350,446,580,35,"Lautstärke der Spielgeräusche",21,Muted);
                    float value=GUI.HorizontalSlider(new Rect(350,494,580,30),AudioListener.volume,0,1);
                    if (value!=AudioListener.volume) { AudioListener.volume=value; PlayerPrefs.SetFloat("SCF.Volume",value); }
                }
                else Text(350,434,580,98,"Teste „Schlag ihn“, „Block ab“ oder „Gib ihm aufs Maul“.\nDie erkannte Aktion erscheint oben.",21,Paper,false,true,true);
            }
            else if (panel==Panel.Join)
            {
                Text(350,194,580,88,"Füge den vollständigen Code deines Freundes ein.\nSteam muss auf beiden PCs laufen.",22,Muted,false,true,true);
                code=GUI.TextField(new Rect(350,307,580,56),code,40,field);
                if (Press(350,396,277,"Einfügen")) code=GUIUtility.systemCopyBuffer.Trim();
                if (Press(643,396,287,"Beitreten",true,!Link.Busy && code.Length>0)) Link.Join(code);
            }
            else if (panel==Panel.Confirm)
            {
                Text(350,208,580,120,Link.IsHost?"Damit schließt du die Lobby für euch beide.":"Du kehrst zum Hauptmenü zurück.",23,Muted,false,true,true);
                if (Press(350,380,580,"Ja, verlassen",true)) { M.Leave(); Show(Panel.Main); }
            }
            else
            {
                Meter(350,216,580);
                if (Press(350,289,580,Mic.Active?"Stummschalten":"Mikrofon aktivieren",true)) Mic.Active=!Mic.Active;
                if (Press(350,365,580,"Runde verlassen")) Show(Panel.Confirm);
            }
            if (Press(350,554,580,Link.Busy?"Abbrechen":"Zurück"))
            { if (Link.Busy) M.Leave(); Show(Panel.Main); }
        }
        void Dev()
        {
            Box(0,0,445,22,Ink);
            Text(5,0,434,22,Link is LoopbackLink ? Link.Status : "Entwicklermodus  /  Steam",14,Gold);
            if (M.Phase!=Stage.Fighting || panel!=Panel.Main) return;
            Box(435,600,568,106,Ink);
            Text(445,602,550,25,$"1–8   Ton {Mic.LatencyMs:F0} ms   Antwort {M.ReplyMs:F0} ms   Sichtbar {M.VisibleMs:F0} ms   RTT {M.RttMs:F0} ms",15,Muted);
            Text(445,628,550,22,"Gerade · Haken · Kick · Griff · Lösen · Block · Vor · Zurück",15,Aqua);
            GUI.SetNextControlName("Parser");
            typed=GUI.TextField(new Rect(445,657,391,37),typed,72,field);
            Editing=GUI.GetNameOfFocusedControl()=="Parser";
            if (Press(846,657,147,"Test",false,true,37))
            { game.Parse(typed); GUI.FocusControl(null); Editing=false; }
        }
    }
}
