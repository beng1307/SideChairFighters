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

    static string Recognize(byte[] wave, float gain, ILocalRecognizer recognizer, out int outputs)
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
        var gate = new SpeechGate();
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
            var commands = new GermanCommands(File.ReadAllText(assets + @"SideChairFighters\Data\Languages\de\Commands.txt"));
            Console.WriteLine(VoiceFiles.SmokeTest(root, commands));
            using (var recognizer = new VoskRecognizer(root, commands.Phrases))
            using (var tts = new SpeechSynthesizer())
            {
                tts.Voice = SpeechSynthesizer.AllVoices.First(x => x.Language.StartsWith("de"));
                Console.WriteLine("Synthetische Teststimme " + tts.Voice.DisplayName);
                int correct = 0, rejected = 0, missed = 0, wrong = 0, duplicates = 0;
                var negatives = new[] { "Nicht schlagen", "Lass das", "Kick oder Schlag",
                    "Heute gehe ich mit meinem Freund ins Kino", "Kannst du mich gut verstehen",
                    "ihn", "Schlag ihn nicht", "Nein, gib ihm aufs Maul", "Kick ihn und hau zu",
                    "Hallo", "Danke", "Bis dann", "Was", "Nein", "Guten Morgen", "Wie geht es dir",
                    "Kommst du morgen zurück", "Ich höre dich", "Bitte warte einen Augenblick",
                    "Ich habe eine Frage", "Wir können jetzt anfangen" };
                foreach (var phrase in commands.Phrases.Concat(negatives))
                {
                    int outputs;
                    var text = Recognize(Synthesize(tts, phrase), 1f, recognizer, out outputs);
                    var move = commands.Parse(text);
                    var expected = commands.Parse(phrase);
                    if (outputs > 1) duplicates++;
                    if (move == expected && expected != null) correct++;
                    else if (move == null && expected == null) rejected++;
                    else if (move == null) missed++;
                    else { Console.WriteLine("Fehlaktion im Testfall {0} ({1})", Array.IndexOf(negatives, phrase), move); wrong++; }
                }
                Console.WriteLine("Richtig {0}, korrekt verworfen {1}, verpasst {2}, falsch {3}, mehrfach {4}",
                    correct, rejected, missed, wrong, duplicates);
                int coreCorrect = 0;
                foreach (string phrase in new[] { "Schlag ihn", "Gib ihm aufs Maul", "Greif ihn", "Kick ihn" })
                {
                    byte[] wave = Synthesize(tts, phrase);
                    foreach (float volume in new[] { .25f, .5f, 1f, 1.5f, 2f })
                    {
                        int outputs;
                        var text = Recognize(wave, volume, recognizer, out outputs);
                        if (outputs == 1 && commands.Parse(text) == commands.Parse(phrase)) coreCorrect++;
                    }
                }
                Console.WriteLine("Kernrufe bei fuenf Pegeln {0}/20", coreCorrect);
                return wrong + missed + duplicates == 0 && coreCorrect == 20 && recognizer.MissingWords == 0 ? 0 : 1;
            }
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e);
            return 1;
        }
    }
}
