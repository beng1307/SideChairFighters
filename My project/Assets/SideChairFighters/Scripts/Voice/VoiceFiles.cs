using System;
using System.Diagnostics;
using System.IO;

namespace SCF
{
    public static class VoiceFiles
    {
        public const string Model = "vosk-model-small-de-0.15";
        public static string Root(string streamingAssetsPath)
        {
            return Path.GetFullPath(Path.Combine(streamingAssetsPath, "SideChairFighters", "Voice"));
        }

        public static void Validate(string streamingAssetsPath)
        {
            var root = Root(streamingAssetsPath);
            Require(root, "win-x64/libvosk.dll", 26447872);
            Require(root, "win-x64/libstdc++-6.dll", 26619146);
            Require(root, "win-x64/libgcc_s_seh-1.dll", 606425);
            Require(root, "win-x64/libwinpthread-1.dll", 366907);
            Require(root, Model + "/am/final.mdl", 15749291);
            Require(root, Model + "/graph/HCLr.fst", 41892842);
            Require(root, Model + "/graph/Gr.fst", 29472167);
            Require(root, Model + "/graph/disambig_tid.int", 42);
            Require(root, Model + "/graph/phones/word_boundary.int", 4506);
            Require(root, Model + "/conf/mfcc.conf", 108);
            Require(root, Model + "/conf/model.conf", 289);
            Require(root, Model + "/ivector/final.dubm", 168048);
            Require(root, Model + "/ivector/final.ie", 8288887);
            Require(root, Model + "/ivector/final.mat", 33775);
            Require(root, Model + "/ivector/global_cmvn.stats", 803);
            Require(root, Model + "/ivector/online_cmvn.conf", 0);
            Require(root, Model + "/ivector/splice.conf", 35);
            Require(root, Model + "/COPYING");
            Require(root, Model + "/README");
            foreach (var notice in new[] { "NOTICE", "Apache-2.0", "GCC-Runtime-Exception", "GPL-3", "OpenBLAS", "Winpthreads" })
                Require(root, "Licenses/" + notice + ".txt");
        }

        static void Require(string root, string path, long size = -1)
        {
            var file = new FileInfo(Path.Combine(root, path));
            if (!file.Exists || (size < 0 ? file.Length == 0 : file.Length != size))
                throw new InvalidDataException("Sprachdatei fehlt oder ist beschädigt: " + path);
        }

        public static string SmokeTest(string streamingAssetsPath, GermanCommands commands)
        {
            var timer = Stopwatch.StartNew();
            using (var recognizer = new VoskRecognizer(streamingAssetsPath, commands.Phrases))
            {
                var silence = new short[320];
                for (int i = 0; i < 50; i++) recognizer.Accept(silence);
                if (recognizer.Finish() != "") throw new InvalidDataException("Unerwartete Ausgabe bei Stille.");
                return "Vosk 0.3.45 Win64, Modell de-0.15, 1 s Stille in " + timer.ElapsedMilliseconds
                    + " ms, fehlende Wörter: " + recognizer.MissingWords;
            }
        }
    }
}
