using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace SCF
{
    public sealed class GermanCommands
    {
        readonly HashSet<string> excluded = new HashSet<string>
        {
            "nicht", "nein", "nich", "nie", "nichts", "kein", "keine", "keinen", "keines", "keinem", "keiner",
            "ohne", "oder", "und", "aber", "stopp", "stop", "unk"
        };
        readonly HashSet<string> fillers = new HashSet<string>
        {
            "bitte", "jetzt", "mal", "komm", "äh", "ähm", "hey", "doch"
        };

        readonly List<string> phrases = new List<string>();
        readonly Dictionary<string, string> commands = new Dictionary<string, string>();
        readonly HashSet<string> moves = new HashSet<string>();

        public IEnumerable<string> MoveIds => moves;
        public IEnumerable<string> Phrases => phrases;

#if UNITY_5_3_OR_NEWER
        public GermanCommands(UnityEngine.TextAsset data) : this(data != null ? data.text : string.Empty) { }
#endif

        public GermanCommands(string definitions)
        {
            foreach (var raw in definitions.Split('\n'))
            {
                var line = raw.Trim().TrimStart('\ufeff');
                if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) continue;
                var cells = line.Split('|');
                var id = cells[0].Trim();
                if (cells.Length < 2 || id.Length > 32 || !Regex.IsMatch(id, @"^[a-z][a-z0-9_]*\.[a-z][a-z0-9_]*$") || !moves.Add(id))
                    throw new InvalidDataException("Ungültige oder doppelte Move-ID im Sprachkatalog: " + id);

                for (int i = 1; i < cells.Length; i++)
                {
                    var phrase = Normalize(cells[i]);
                    var alias = phrase?.Replace("ß", "ss");
                    if (string.IsNullOrEmpty(alias) || commands.ContainsKey(alias))
                        throw new InvalidDataException("Ungültiger oder mehrdeutiger Alias bei " + id + ": " + cells[i]);
                    commands.Add(alias, id);
                    phrases.Add(phrase); // Vosk distinguishes “reiß” and “reiss”.
                }
            }
            if (moves.Count == 0) throw new InvalidDataException("Deutscher Sprachkatalog fehlt oder ist leer.");
        }

        public string Parse(string text)
        {
            // Match the entire utterance. This lets a longer alias win over its
            // prefix while rejecting two simultaneous commands or casual speech.
            var alias = Normalize(text)?.Replace("ß", "ss");
            return alias != null && commands.TryGetValue(alias, out var move) ? move : null;
        }

        string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length > 120) return null;
            var lower = text.Normalize(NormalizationForm.FormC).ToLowerInvariant().Replace("ẞ", "ß")
                .Replace("’", "").Replace("'", "");
            var remaining = new List<string>();
            int fillerCount = 0;
            foreach (Match token in Regex.Matches(lower, @"[\p{L}\p{Nd}]+"))
            {
                var word = token.Value;
                if (excluded.Contains(word)) return null;
                if (fillers.Contains(word))
                {
                    if (++fillerCount > 3) return null;
                    continue;
                }
                remaining.Add(word);
            }
            if (remaining.Count == 0 || remaining.Count > 8) return null;
            var phrase = string.Join(" ", remaining);
            if (phrase == "lass das") return null;
            return Regex.Replace(phrase, @"\bauf das\b", "aufs");
        }
    }
}
