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
        const string EnglishAsset = "Assets/SideChairFighters/Data/Languages/en/Commands.txt";
        GermanCommands parser;

        [OneTimeSetUp]
        public void Load() => parser = new GermanCommands(
            AssetDatabase.LoadAssetAtPath<TextAsset>(Asset), AssetDatabase.LoadAssetAtPath<TextAsset>(EnglishAsset));

        [TestCase("punch.quick", "Schlag ihn|Schlag zu|Hau zu|Box ihn|Hau ihn|Gib ihm|Greif ihn an|Schlag ihm ins Gesicht")]
        [TestCase("punch.heavy", "Gib ihm aufs Maul|Hau ihm eine rein|Hau ihm aufs Maul|Hau fest zu|Schlag hart zu|Gib ihm eine|Zieh durch|Haken")]
        [TestCase("kick.front", "Kick ihn|Kick|Tritt ihn|Tritt zu|Gib ihm einen Kick|Tritt ihm in den Bauch")]
        [TestCase("grab.short", "Greif ihn|Pack ihn|Schnapp ihn dir|Pack ihn dir|Halt ihn fest|Greif zu")]
        [TestCase("grab.release", "Lass los|Loslassen|Lass ihn los|Befrei dich|Reiß dich los")]
        [TestCase("guard.high", "Block|Block ab|Deckung|Schütz dich|Hände hoch|Deck dich")]
        [TestCase("step.in", "Geh ran|Näher ran|Geh vor|Vorwärts|Geh zu ihm|Geh auf ihn zu")]
        [TestCase("step.out", "Zurück|Geh zurück|Abstand|Geh weg|Weich zurück|Geh auf Abstand")]
        [TestCase("step.left", "Geh nach links|Geh links|Nach links")]
        [TestCase("step.right", "Geh nach rechts|Geh rechts|Nach rechts")]
        [TestCase("step.in_left", "Geh nach vorne links|Geh vor links")]
        [TestCase("step.in_right", "Geh nach vorne rechts|Geh vor rechts")]
        [TestCase("step.out_left", "Geh nach hinten links|Geh zurück links")]
        [TestCase("step.out_right", "Geh nach hinten rechts|Geh zurück rechts")]
        [TestCase("move.circle", "Umkreis ihn|Kreis um ihn")]
        [TestCase("move.face", "Dreh dich zu ihm|Sieh ihn an")]
        [TestCase("move.stop", "Bleib stehen|Stopp")]
        [TestCase("punch.heavy", "Gib ihm auf das Maul|„GIB IHM AUF'S MAUL!“|Komm, gib ihm jetzt bitte auf’s Maul!")]
        [TestCase("grab.release", "REISS DICH LOS!|Reiß dich bitte los.")]
        [TestCase("guard.high", "HÄNDE HOCH!|ha\u0308nde hoch|Jetzt, Block ab!")]
        [TestCase("punch.quick", "Punch him|Hit him|Quick punch")]
        [TestCase("punch.heavy", "Heavy punch|Hit him hard|Throw a hook")]
        [TestCase("kick.front", "Kick him|Kick|Front kick")]
        [TestCase("grab.short", "Grab him|Hold him")]
        [TestCase("grab.release", "Let go|Release him|Break free")]
        [TestCase("guard.high", "Block|Block it|Hands up")]
        [TestCase("step.in", "Move forward|Go forward|Move closer|Walk towards him")]
        [TestCase("step.out", "Move back|Go back|Back away|Keep your distance")]
        [TestCase("step.left", "Move left|Go left|Step left|PLEASE MOVE LEFT NOW!")]
        [TestCase("step.right", "Move right|Go right|Step right")]
        [TestCase("step.in_left", "Move forward left|Go forward left")]
        [TestCase("step.in_right", "Move forward right|Go forward right")]
        [TestCase("step.out_left", "Move back left|Go back left")]
        [TestCase("step.out_right", "Move back right|Go back right")]
        [TestCase("move.circle", "Circle him|Go around him")]
        [TestCase("move.face", "Face him|Turn to face him")]
        [TestCase("move.stop", "Stop|Stand still|Stop moving")]
        public void CompleteUtteranceMatchesOneMove(string move, string cases)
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
        [TestCase("Stopp, Schlag ihn")]
        [TestCase("Bleib nicht stehen")]
        [TestCase("Move left and hit him")]
        [TestCase("Kick him or grab him")]
        [TestCase("Do not hit him")]
        [TestCase("Don't kick him")]
        [TestCase("No, move left")]
        [TestCase("Stop, punch him")]
        [TestCase("Face him [unk]")]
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

        [TestCase("a.b|Punch")]
        [TestCase("a.b|Punch\nc.d|Kick")]
        [TestCase("a.b|Kick|Kick\nc.d|Block")]
        [TestCase("a.b|Kick\nc.d|Block\ne.f|Stop")]
        public void RejectsInconsistentTranslations(string input) =>
            Assert.Throws<InvalidDataException>(() => new GermanCommands("a.b|Kick\nc.d|Block", input));

        [Test]
        public void EachRecognizerUsesItsOwnVocabulary()
        {
            CollectionAssert.Contains(parser.Phrases, "geh nach links");
            CollectionAssert.DoesNotContain(parser.Phrases, "move left");
            CollectionAssert.Contains(parser.EnglishPhrases, "move left");
            CollectionAssert.DoesNotContain(parser.EnglishPhrases, "geh nach links");
        }

        [Test]
        public void TestOnlyJabDoesNotChangeLiveCommands()
        {
            var extra = new GermanCommands(File.ReadAllText(Asset) + "\npunch.jab_left|Linke Gerade");
            Assert.AreEqual("punch.jab_left", extra.Parse("Linke Gerade!"));
            Assert.IsNull(parser.Parse("Linke Gerade"));
            Assert.AreEqual(17, parser.MoveIds.Count());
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

        [TestCase(false, 21)]
        [TestCase(true, 25)]
        public void WaitsForCompletePhraseAndAllowsTwoCalls(bool english, int quietFrames)
        {
            var gate = new SpeechGate(english);
            var voice = Enumerable.Repeat((short)3000, SpeechGate.Samples).ToArray();
            var silence = new short[SpeechGate.Samples];
            // A pause just below the end threshold must not detach a negation.
            for (int call = 0; call < 2; call++)
            {
                for (int i = 0; i < 10; i++) Assert.IsNull(gate.Read(voice, 1));
                for (int i = 1; i < quietFrames; i++) Assert.IsNull(gate.Read(silence, 2));
                for (int i = 0; i < 10; i++) Assert.IsNull(gate.Read(voice, 3));
                for (int i = 1; i < quietFrames; i++) Assert.IsNull(gate.Read(silence, 4));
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
