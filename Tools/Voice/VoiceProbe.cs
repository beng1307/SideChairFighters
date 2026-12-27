// Developer test only. Generate transient WAV samples from a local Windows voice.
// Never access the microphone or persist audio. Build with probe.cmd.
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SCF;
using Windows.Media.SpeechSynthesis;

public static class VoiceProbe
{
    // Resolve the WinRT adapters at run time, so a separate UWP SDK is unnecessary.
    static SpeechSynthesisStream AwaitSpeech(object operation)
    {
        var method = typeof(WindowsRuntimeSystemExtensions).GetMethods().First(m =>
            m.Name == "AsTask" && m.IsGenericMethod && m.GetGenericArguments().Length == 1 &&
            m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType.Name == "IAsyncOperation`1");
        return ((Task<SpeechSynthesisStream>)method.MakeGenericMethod(typeof(SpeechSynthesisStream))
            .Invoke(null, new[] { operation })).Result;
    }

    static Stream ReadSpeech(object result)
    {
        var method = typeof(WindowsRuntimeStreamExtensions).GetMethods().First(m =>
            m.Name == "AsStreamForRead" && m.GetParameters().Length == 1);
        return (Stream)method.Invoke(null, new[] { result });
    }

    static byte[] Synthesize(SpeechSynthesizer tts, string text)
    {
        using (var result = AwaitSpeech(tts.SynthesizeTextToStreamAsync(text)))
        using (var stream = ReadSpeech(result))
        using (var reader = new BinaryReader(stream))
            return reader.ReadBytes((int)stream.Length);
    }

    static string Recognize(byte[] wave, float gain, ILocalRecognizer recognizer, bool english, out int outputs)
    {
        outputs = 0;
        int offset = 12;
        while (BitConverter.ToInt32(wave, offset) != 0x61746164) offset += 8 + BitConverter.ToInt32(wave, offset + 4);
        int channels = BitConverter.ToInt16(wave, 22);
        int rate = BitConverter.ToInt32(wave, 24);
        if (BitConverter.ToInt16(wave, 34) != 16) throw new InvalidDataException("Expected 16-bit PCM.");
        int samples = BitConverter.ToInt32(wave, offset + 4) / 2;
        float[] input = new float[channels * rate / 50];
        short[] frame = new short[SpeechGate.Samples];
        var gate = new SpeechGate(english);
        string text = "";
        for (int i = 0; i < samples + rate * channels; i += input.Length)
        {
            for (int n = 0; n < input.Length; n++)
                input[n] = i + n < samples ? gain * BitConverter.ToInt16(wave, offset + 8 + 2 * (i + n)) / 32768f : 0;
            SpeechGate.Convert(input, channels, frame);
            var segment = gate.Read(frame, (i + input.Length) / (double)(rate * channels));
            if (segment == null) continue;
            recognizer.Reset();
            recognizer.Accept(segment);
            text = recognizer.Finish();
            outputs++;
        }
        return text;
    }

    static int Main(string[] args)
    {
        try
        {
            const string assets = @"My project\Assets\";
            string root = args.Length == 0 ? assets + "StreamingAssets" : args[0];
            const string catalogs = assets + @"SideChairFighters\Data\Languages\";
            var commands = new GermanCommands(File.ReadAllText(catalogs + @"de\Commands.txt"),
                File.ReadAllText(catalogs + @"en\Commands.txt"));
            Console.WriteLine(VoiceFiles.SmokeTest(root, commands));
            bool german = Test(root, commands, false);
            bool english = Test(root, commands, true);
            return german && english ? 0 : 1;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e);
            return 1;
        }
    }

    static bool Test(string root, GermanCommands commands, bool english)
    {
        var phrases = (english ? commands.EnglishPhrases : commands.Phrases).ToArray();
        using (var recognizer = new VoskRecognizer(root, phrases, english))
        using (var tts = new SpeechSynthesizer())
        {
            tts.Voice = SpeechSynthesizer.AllVoices.First(x => x.Language.StartsWith(english ? "en" : "de"));
            Console.WriteLine("Synthetische Teststimme " + tts.Voice.DisplayName);
            int correct = 0, rejected = 0, missed = 0, wrong = 0, duplicates = 0;
            for (int i = 0; i < phrases.Length; i++)
                if (phrases[i].Split(' ').Any(word => !recognizer.HasWord(word)))
                    Console.WriteLine("Unbekanntes Wort in Fall {0}", i);
            var negatives = english
                ? new[] { "Do not punch him", "Don't kick him", "No, move left", "Kick or punch",
                    "Kick him and block", "Don't go back", "How is it going", "See you tomorrow",
                    "I can hear you", "The block on the table", "What", "Yes", "No", "Hello",
                    "Thanks", "Good morning", "Wait a second", "That was a nice kick",
                    "Can you hear me", "What's your name", "I have a question" }
                : new[] { "Nicht schlagen", "Lass das", "Kick oder Schlag",
                    "Heute gehe ich mit meinem Freund ins Kino", "Kannst du mich gut verstehen",
                    "ihn", "Schlag ihn nicht", "Nein, gib ihm aufs Maul", "Kick ihn und hau zu",
                    "Hallo", "Danke", "Bis dann", "Was", "Nein", "Guten Morgen", "Wie geht es dir",
                    "Kommst du morgen zurück", "Ich höre dich", "Bitte warte einen Augenblick",
                    "Ich habe eine Frage", "Wir können jetzt anfangen" };
            if (phrases.Any(p => commands.Parse(p) == null) || negatives.Any(p => commands.Parse(p) != null))
                throw new InvalidDataException("Testdaten widersprechen dem Sprachkatalog.");
            foreach (var phrase in phrases.Concat(negatives))
            {
                int outputs;
                var text = Recognize(Synthesize(tts, phrase), 1f, recognizer, english, out outputs);
                var move = commands.Parse(text);
                var expected = commands.Parse(phrase);
                if (outputs > 1)
                {
                    Console.WriteLine("Mehrfachsegment in Fall {0}", Array.IndexOf(expected == null ? negatives : phrases, phrase));
                    duplicates++;
                }
                if (move == expected && expected != null) correct++;
                else if (move == null && expected == null) rejected++;
                else if (move == null)
                {
                    Console.WriteLine("Verpasst in Fall {0} ({1})", Array.IndexOf(phrases, phrase), expected);
                    missed++;
                }
                else
                {
                    Console.WriteLine("Fehlaktion in Fall {0} ({1})", Array.IndexOf(expected == null ? negatives : phrases, phrase), move);
                    wrong++;
                }
            }
            Console.WriteLine("Richtig {0}, korrekt verworfen {1}, verpasst {2}, falsch {3}, mehrfach {4}",
                correct, rejected, missed, wrong, duplicates);
            int coreCorrect = 0;
            var core = english ? new[] { "Punch him", "Heavy punch", "Grab him", "Kick him" }
                : new[] { "Schlag ihn", "Gib ihm aufs Maul", "Greif ihn", "Kick ihn" };
            foreach (string phrase in core)
            {
                byte[] wave = Synthesize(tts, phrase);
                foreach (float volume in new[] { .25f, .5f, 1f, 1.5f, 2f })
                {
                    int outputs;
                    var text = Recognize(wave, volume, recognizer, english, out outputs);
                    if (outputs == 1 && commands.Parse(text) == commands.Parse(phrase)) coreCorrect++;
                }
            }
            Console.WriteLine("Kernrufe bei fuenf Pegeln {0}/20", coreCorrect);
            return wrong + missed + duplicates == 0 && coreCorrect == 20 && recognizer.MissingWords == 0;
        }
    }
}
