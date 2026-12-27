using System;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace SCF
{
    // One instance, owned exclusively by the speech worker. One final per utterance.
    public interface ILocalRecognizer : IDisposable
    {
        void Accept(short[] samples);
        string Finish();
        void Reset();
    }

    public sealed class VoskRecognizer : ILocalRecognizer
    {
        // Vosk 0.3.45 C ABI. Resolve from the bundled directory only, without
        // changing PATH, the working directory or Unity's DLL search order.
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        static extern IntPtr LoadLibraryExW(string file, IntPtr reserved, uint flags);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        static extern int WideCharToMultiByte(uint codePage, uint flags, string text, int length,
            [Out] byte[] bytes, int capacity, IntPtr defaultChar, IntPtr substituted);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        static extern uint GetShortPathNameW(string path, StringBuilder shortPath, uint capacity);
        [DllImport("kernel32.dll", ExactSpelling = true)]
        static extern IntPtr GetProcAddress(IntPtr lib, string name);
        [DllImport("kernel32.dll")]
        static extern bool FreeLibrary(IntPtr lib);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void SetLogLevel(int value);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr LoadModel(byte[] path);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr CreateDecoder(IntPtr model, float rate, byte[] grammar);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void Visit(IntPtr handle);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Find(IntPtr model, byte[] word);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Feed(IntPtr decoder, [In] short[] pcm, int count);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr Final(IntPtr decoder);

        IntPtr library, model, decoder;
        readonly Visit releaseModel, releaseDecoder, reset;
        readonly Feed feed;
        readonly Final final;
        readonly Find find;
        public int MissingWords { get; private set; }

        public VoskRecognizer(string streamingAssetsPath, IEnumerable<string> phrases, bool english = false)
        {
            VoiceFiles.Validate(streamingAssetsPath);
            var root = VoiceFiles.Root(streamingAssetsPath);
            const uint DllLoadDirAndSystem32 = 0x100 | 0x800;
            library = LoadLibraryExW(Path.Combine(root, "win-x64", "libvosk.dll"), IntPtr.Zero, DllLoadDirAndSystem32);
            if (library == IntPtr.Zero) throw new DllNotFoundException("libvosk.dll");
            try
            {
                Bind<SetLogLevel>("vosk_set_log_level")(-1);
                releaseModel = Bind<Visit>("vosk_model_free");
                releaseDecoder = Bind<Visit>("vosk_recognizer_free");
                feed = Bind<Feed>("vosk_recognizer_accept_waveform_s");
                final = Bind<Final>("vosk_recognizer_final_result");
                reset = Bind<Visit>("vosk_recognizer_reset");
                find = Bind<Find>("vosk_model_find_word");
                var name = english ? VoiceFiles.EnglishModel : VoiceFiles.Model;
                model = Bind<LoadModel>("vosk_model_new")(EncodePath(Path.Combine(root, name)));
                if (model == IntPtr.Zero) throw new InvalidDataException("Sprachmodell nicht lesbar. Kürzeren Pfad ohne Sonderzeichen versuchen.");
                decoder = Bind<CreateDecoder>("vosk_recognizer_new_grm")(model, 16000, Encode(Grammar(phrases, english)));
                if (decoder == IntPtr.Zero) throw new InvalidDataException("Wortschatz konnte nicht geladen werden.");
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        static byte[] EncodePath(string path)
        {
            // The Windows wheel opens model files through the narrow CRT API.
            // Unlike grammar strings it needs the system code page, not UTF-8.
            var alias = new StringBuilder(512);
            uint length = GetShortPathNameW(path, alias, (uint)alias.Capacity);
            if (length > 0 && length < alias.Capacity) path = alias.ToString();
            var bytes = new byte[4 * path.Length + 1];
            if (WideCharToMultiByte(0, 0, path, -1, bytes, bytes.Length, IntPtr.Zero, IntPtr.Zero) == 0)
                throw new InvalidDataException("Sprachmodell unter diesem Windows-Pfad nicht lesbar.");
            return bytes;
        }

        public bool HasWord(string word) { return find(model, Encode(word)) >= 0; }

        string Grammar(IEnumerable<string> phrases, bool english)
        {
            var known = new List<string>();
            var missing = new HashSet<string>();
            foreach (var phrase in phrases)
            {
                // Don't let Vosk silently shorten a phrase by dropping unknown words.
                bool valid = true;
                foreach (var word in phrase.Split(' '))
                {
                    if (HasWord(word)) continue;
                    missing.Add(word);
                    valid = false;
                }
                if (valid) known.Add(phrase);
            }
            MissingWords = missing.Count;
            if (known.Count == 0) throw new InvalidDataException("Keine bekannten Zurufe.");
            // Allow non-commands so noise and conversations need not become moves.
            known.Add("[unk]");
            if (english)
            {
                known.Add("no not never nothing or and but without");
                known.Add("do not");
                known.Add("don't");
                known.Add("please now hey");
            }
            else
            {
                known.Add("nicht nein nie nichts kein keine oder und aber ohne");
                known.Add("nicht schlagen");
                known.Add("lass das");
                known.Add("bitte jetzt mal komm hey doch");
                known.Add("auf das");
            }
            // Common standalone words heard on a parallel call are distractors.
            // A restricted grammar without them decoded “Danke” as a kick.
            var distractors = english
                ? new[] { "yes", "no", "what", "hello", "thanks", "okay", "wait", "good", "bye" }
                : new[] { "ja", "nein", "was", "hallo", "danke", "okay", "warte", "gut", "tschüss" };
            foreach (var word in distractors)
                if (HasWord(word)) known.Add(word);
            return "[\"" + string.Join("\",\"", known) + "\"]";
        }

        static byte[] Encode(string value) { return Encoding.UTF8.GetBytes(value + "\0"); }

        T Bind<T>(string name) where T : class
        {
            var address = GetProcAddress(library, name);
            if (address == IntPtr.Zero) throw new EntryPointNotFoundException(name);
            return (T)(object)Marshal.GetDelegateForFunctionPointer(address, typeof(T));
        }

        public void Accept(short[] samples)
        {
            if (feed(decoder, samples, samples.Length) < 0)
                throw new InvalidDataException("Vosk konnte Audiodaten nicht verarbeiten.");
        }

        public string Finish()
        {
            // The pointer is borrowed until the next call on this decoder.
            var result = final(decoder);
            if (result == IntPtr.Zero) return "";
            int size = 0;
            while (size < 4096 && Marshal.ReadByte(result, size) != 0) size++;
            if (size == 4096) return "";
            var bytes = new byte[size];
            Marshal.Copy(result, bytes, 0, bytes.Length);
            var json = Encoding.UTF8.GetString(bytes);
            // Vosk's grammar contains only letters, spaces and [unk].
            var match = System.Text.RegularExpressions.Regex.Match(json, "\"text\"\\s*:\\s*\"([^\"\\\\]*)\"");
            return match.Success ? match.Groups[1].Value.Trim() : "";
        }

        public void Reset() { reset(decoder); }

        public void Dispose()
        {
            if (decoder != IntPtr.Zero) releaseDecoder(decoder);
            if (model != IntPtr.Zero) releaseModel(model);
            if (library != IntPtr.Zero) FreeLibrary(library);
            library = model = decoder = IntPtr.Zero;
        }
    }
}
