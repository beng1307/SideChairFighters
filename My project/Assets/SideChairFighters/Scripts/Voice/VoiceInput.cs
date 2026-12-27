using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SCF
{
    [DefaultExecutionOrder(100)] // Deliver only after the scene has flushed input for stage transitions.
    [DisallowMultipleComponent]
    public sealed class VoiceInput : MonoBehaviour
    {
        const string Default = "Windows-Standard", DeviceKey = "SCF.Microphone", PttKey = "SCF.PushToTalk";
        const string EnglishKey = "SCF.English";
        SpeechGate gate = new SpeechGate();
        readonly short[] pcm = new short[SpeechGate.Samples];
        SpeechWorker worker;
        string[] phrases, englishPhrases;
        bool english;
        AudioClip clip;
        string current;
        bool ptt, held;
        int cursor, frames;
        double lastRead, nextScan;
        float[] input;
        string message;

        public string[] Devices { get; private set; } = Array.Empty<string>();
        public string Device { get; private set; } = Default;
        public float Level { get; private set; }
        public float LatencyMs { get; private set; }
        public event Action<string> Recognized;

        public string Status
        {
            get
            {
                if (!string.IsNullOrEmpty(message)) return message;
                if (Devices.Length == 0) return "Kein Mikrofon. Windows-Zugriff prüfen.";
                if (!Active) return "Stumm";
                if (!worker.Ready) return English ? "Lade englisches Sprachmodell …" : "Lade deutsches Sprachmodell …";
                if (Level >= .98f) return "Übersteuert – etwas leiser sprechen";
                if (ptt) return held ? "Sprechtaste aktiv" : "Leertaste zum Sprechen halten";
                return "Mikrofon aktiv";
            }
        }

        public bool Active
        {
            get => clip != null;
            set
            {
                if (value == Active) return;
                if (!value) StopCapture();
                else StartCapture();
            }
        }

        public bool PushToTalk
        {
            get => ptt;
            set
            {
                if (ptt == value) return;
                ptt = value;
                PlayerPrefs.SetInt(PttKey, value ? 1 : 0);
                Flush();
            }
        }

        public bool English
        {
            get => english;
            set
            {
                if (english == value) return;
                bool resume = Active;
                StopCapture();
                worker?.Dispose();
                worker = null;
                english = value;
                gate = new SpeechGate(english);
                PlayerPrefs.SetInt(EnglishKey, english ? 1 : 0);
                message = null;
                if (resume) StartCapture();
            }
        }

        void Awake()
        {
            Device = PlayerPrefs.GetString(DeviceKey, Default);
            ptt = PlayerPrefs.GetInt(PttKey) != 0;
            Scan();
        }

        public void Configure(GermanCommands commands)
        {
            StopCapture();
            worker?.Dispose();
            worker = null;
            phrases = commands.Phrases.ToArray();
            englishPhrases = commands.EnglishPhrases.ToArray();
            english = englishPhrases.Length > 0 && PlayerPrefs.GetInt(EnglishKey) != 0;
            gate = new SpeechGate(english);
        }

        public void Select(string device)
        {
            bool resume = Active;
            StopCapture();
            Device = Array.IndexOf(Devices, device) >= 0 ? device : Default;
            PlayerPrefs.SetString(DeviceKey, Device);
            message = null;
            if (resume) StartCapture();
        }

        void Scan()
        {
            nextScan = Time.realtimeSinceStartupAsDouble + 1.5;
            var devices = Microphone.devices;
            Devices = devices.Length == 0 ? devices : new[] { Default }.Concat(devices).ToArray();
            if (devices.Length == 0 && Active)
            {
                StopCapture();
                message = "Mikrofon getrennt. Gerät wählen und erneut aktivieren.";
            }
            else if (devices.Length != 0 && Array.IndexOf(Devices, Device) < 0)
            {
                Select(Default);
            }
        }

        void StartCapture()
        {
            message = null;
            bool useEnglish = English;
            var vocabulary = useEnglish ? englishPhrases : phrases;
            if (Devices.Length == 0 || vocabulary == null || vocabulary.Length == 0)
            {
                message = Devices.Length == 0 ? "Kein Mikrofon. Windows-Zugriff prüfen." : "Sprachkatalog fehlt.";
                return;
            }
            try
            {
                current = Device == Default ? null : Device;
                Microphone.GetDeviceCaps(current, out int min, out int max);
                int rate = max > 0 ? Mathf.Clamp(16000, min, max) : 16000;
                clip = Microphone.Start(current, true, 3, rate);
                if (clip == null) throw new InvalidOperationException();
                frames = Mathf.RoundToInt(clip.frequency / 50f);
                input = new float[frames * clip.channels];
                string root = Application.streamingAssetsPath;
                if (worker == null) worker = new SpeechWorker(() => new VoskRecognizer(root, vocabulary, useEnglish));
                Flush();
            }
            catch (Exception) { DeviceError(); }
        }

        public void Flush()
        {
            worker?.Flush();
            gate.Clear();
            held = false;
            Level = 0;
            LatencyMs = 0;
            lastRead = Time.realtimeSinceStartupAsDouble;
            cursor = Active ? Math.Max(0, Microphone.GetPosition(current)) : 0;
        }

        void Update()
        {
            double now = Time.realtimeSinceStartupAsDouble;
            if (now >= nextScan) Scan();
            if (!Active) return;
            if (worker.Error != null)
            {
                message = worker.Error;
                StopCapture();
                worker.Dispose();
                worker = null;
                return;
            }
            try { Capture(now); }
            catch (Exception) { DeviceError(); return; }
            string text = worker.Take(out double endTime);
            if (text == null || !Active || now - endTime > 1.5) return;
            LatencyMs = (float)Math.Max(0, (now - endTime) * 1000);
            Recognized?.Invoke(text);
        }

        void Capture(double now)
        {
            Level = Mathf.Max(0, Level - Time.unscaledDeltaTime * 1.8f);
            int position = Microphone.GetPosition(current);
            if (position < 0 || (now - lastRead > 1 && !Microphone.IsRecording(current)))
            {
                DeviceError();
                return;
            }
            int available = (position - cursor + clip.samples) % clip.samples;
            if (now - lastRead > 2.8 || available > clip.frequency)
            {
                // Audio lost to a stall must not become a delayed action.
                Flush();
                return;
            }
            bool talking = !ptt || (Keyboard.current != null && Keyboard.current.spaceKey.isPressed);
            while (available >= frames)
            {
                // GetData wraps at the end of a looping clip.
                if (!clip.GetData(input, cursor)) throw new InvalidOperationException();
                available -= frames;
                cursor = (cursor + frames) % clip.samples;
                lastRead = now;
                Level = Mathf.Max(Level, SpeechGate.Convert(input, clip.channels, pcm));
                if (!talking && !held) continue;
                var utterance = gate.Read(pcm, now - (double)available / clip.frequency);
                worker.Submit(utterance, gate.EndTime);
            }
            if (!talking && held) worker.Submit(gate.Finish(), gate.EndTime);
            held = talking;
        }

        void DeviceError()
        {
            StopCapture();
            message = "Mikrofon nicht verfügbar. Windows-Berechtigung und Gerät prüfen.";
        }

        void StopCapture()
        {
            if (clip != null)
            {
                Microphone.End(current);
                Destroy(clip);
                clip = null;
            }
            current = null;
            input = null;
            Array.Clear(pcm, 0, pcm.Length);
            Flush();
        }

        void OnDisable()
        {
            StopCapture();
            worker?.Dispose();
            worker = null;
        }
    }
}
