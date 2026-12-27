using System;
using System.IO;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SCF.Tests
{
    public sealed class VoiceTests
    {
        const string Asset = "Assets/SideChairFighters/Data/Languages/de/Commands.txt";
        GermanCommands parser;

        [OneTimeSetUp]
        public void Load() => parser = new GermanCommands(AssetDatabase.LoadAssetAtPath<TextAsset>(Asset));

        [TestCase("punch.quick", "Schlag ihn|Schlag zu|Hau zu|Box ihn|Hau ihn|Gib ihm|Greif ihn an|Schlag ihm ins Gesicht")]
        [TestCase("punch.heavy", "Gib ihm aufs Maul|Hau ihm eine rein|Hau ihm aufs Maul|Hau fest zu|Schlag hart zu|Gib ihm eine|Zieh durch|Haken")]
        [TestCase("kick.front", "Kick ihn|Kick|Tritt ihn|Tritt zu|Gib ihm einen Kick|Tritt ihm in den Bauch")]
        [TestCase("grab.short", "Greif ihn|Pack ihn|Schnapp ihn dir|Pack ihn dir|Halt ihn fest|Greif zu")]
        [TestCase("grab.release", "Lass los|Loslassen|Lass ihn los|Befrei dich|Reiß dich los")]
        [TestCase("guard.high", "Block|Block ab|Deckung|Schütz dich|Hände hoch|Deck dich")]
        [TestCase("step.in", "Geh ran|Näher ran|Geh vor|Vorwärts|Geh zu ihm")]
        [TestCase("step.out", "Zurück|Geh zurück|Abstand|Geh weg|Weich zurück")]
        [TestCase("punch.heavy", "Gib ihm auf das Maul|„GIB IHM AUF'S MAUL!“|Komm, gib ihm jetzt bitte auf’s Maul!")]
        [TestCase("grab.release", "REISS DICH LOS!|Reiß dich bitte los.")]
        [TestCase("guard.high", "HÄNDE HOCH!|ha\u0308nde hoch|Jetzt, Block ab!")]
        public void AllGermanAliases(string move, string cases)
        {
            foreach (var phrase in cases.Split('|'))
                Assert.That(parser.Parse(phrase), Is.EqualTo(move), phrase);
        }

        [TestCase("Nicht schlagen")]
        [TestCase("Schlag ihn nicht")]
        [TestCase("nein, gib ihm aufs Maul")]
        [TestCase("Lass das")]
        [TestCase("ihn")]
        [TestCase("Kick oder Schlag")]
        [TestCase("Kick ihn Schlag ihn")]
        [TestCase("Kick [unk]")]
        [TestCase("Hau zu und geh weg")]
        [TestCase("Der Kick war gar nicht schlecht")]
        [TestCase("Wenn wir uns morgen treffen, bring bitte den Block vom Tisch mit")]
        [TestCase("Bitte komm mal jetzt Kick")]
        [TestCase("Abstandshalter")]
        [TestCase("...")]
        [TestCase("")]
        [TestCase(null)]
        public void RejectsConflictsNegationAndChatter(string input) => Assert.IsNull(parser.Parse(input));

        [TestCase("a.b|Zurück|zurück!")]
        [TestCase("a.b|Zurück\na.b|Vor")]
        [TestCase("a.b|Gib ihm aufs Maul\nc.d|Gib ihm auf das Maul")]
        [TestCase("a.b|nicht schlagen")]
        [TestCase("a.b|Bitte")]
        [TestCase("bad id|zu")]
        [TestCase("a.b|")]
        [TestCase("")]
        public void RejectsBrokenData(string input) =>
            Assert.Throws<InvalidDataException>(() => new GermanCommands(input));

        [Test]
        public void TestOnlyJabDoesNotChangeLiveCommands()
        {
            var extra = new GermanCommands(File.ReadAllText(Asset) + "\npunch.jab_left|Linke Gerade");
            Assert.AreEqual("punch.jab_left", extra.Parse("Linke Gerade!"));
            Assert.IsNull(parser.Parse("Linke Gerade"));
            Assert.AreEqual(8, parser.MoveIds.Count());
        }

        [TestCase(48000, 2)]
        [TestCase(44100, 2)]
        [TestCase(8000, 1)]
        public void PcmRateChannelsAndMeter(int rate, int channels)
        {
            var input = new float[channels * rate / 50];
            for (int i = 0; i < input.Length; i += channels) input[i] = 1;
            var frame = new short[SpeechGate.Samples];
            Assert.AreEqual(1, SpeechGate.Convert(input, channels, frame));
            Assert.IsTrue(frame.All(s => s == 32767 / channels));
        }

        [Test]
        public void WaitsForCompletePhraseAndAllowsTwoCalls()
        {
            var gate = new SpeechGate();
            var voice = Enumerable.Repeat((short)3000, SpeechGate.Samples).ToArray();
            var silence = new short[SpeechGate.Samples];
            // Two identical calls, each with a 200 ms pause after the prefix.
            for (int call = 0; call < 2; call++)
            {
                for (int i = 0; i < 10; i++) Assert.IsNull(gate.Read(voice, 1));
                for (int i = 0; i < 10; i++) Assert.IsNull(gate.Read(silence, 2));
                for (int i = 0; i < 10; i++) Assert.IsNull(gate.Read(voice, 3));
                for (int i = 0; i < 20; i++) Assert.IsNull(gate.Read(silence, 4));
                var phrase = gate.Read(silence, 4);
                Assert.IsNotNull(phrase);
                Assert.AreEqual(3, gate.EndTime);
                Assert.AreEqual(20 * SpeechGate.Samples, phrase.Count(s => s != 0));
                Assert.IsNull(gate.Finish());
            }
            for (int i = 0; i < 10; i++) gate.Read(voice, 5);
            gate.Clear();
            Assert.IsNull(gate.Finish());
        }

        sealed class SlowRecognizer : ILocalRecognizer
        {
            public readonly ManualResetEventSlim Started = new ManualResetEventSlim();
            public readonly ManualResetEventSlim Continue = new ManualResetEventSlim();
            short id;
            public void Reset() { }
            public void Accept(short[] samples)
            {
                id = samples[0];
                Started.Set();
                Continue.Wait(2000);
            }
            public string Finish() => id == 1 ? "Schlag ihn" : "Gib ihm aufs Maul";
            public void Dispose() { Started.Dispose(); Continue.Dispose(); }
        }

        [Test]
        public void FlushInvalidatesPendingAndInFlightResults()
        {
            var fake = new SlowRecognizer();
            using (var worker = new SpeechWorker(() => fake))
            {
                worker.Submit(new short[] { 1 }, 123);
                Assert.True(fake.Started.Wait(2000));
                worker.Submit(new short[] { 1 }, 234);
                worker.Flush();
                worker.Submit(new short[] { 2 }, 345);
                fake.Continue.Set();
                string text = null;
                double time = 0;
                Assert.True(SpinWait.SpinUntil(() => (text = worker.Take(out time)) != null, 2000));
                Assert.AreEqual(345, time);
                Assert.AreEqual("punch.heavy", parser.Parse(text));
                Assert.IsNull(worker.Take(out _));
            }
        }

        [Test]
        public void RequiresBundledSpeechFiles()
        {
            Assert.Throws<InvalidDataException>(() => VoiceFiles.Validate("MissingStreamingAssets"));
            VoiceFiles.Validate(Application.streamingAssetsPath);
        }

#if UNITY_EDITOR_WIN
        [Test]
        public void NativeVoskKnowsLiveVocabularyAndIgnoresSilence()
        {
            var result = VoiceFiles.SmokeTest(Application.streamingAssetsPath, parser);
            Assert.That(result, Does.EndWith("fehlende Wörter: 0"));
        }
#endif
    }
}
