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
            "ohne", "oder", "und", "aber", "unk",
            "no", "not", "never", "nothing", "dont", "without", "or", "and", "but"
        };
        readonly HashSet<string> fillers = new HashSet<string>
        {
            "bitte", "jetzt", "mal", "komm", "äh", "ähm", "hey", "doch", "please", "now"
        };

        readonly List<string> phrases = new List<string>();
        readonly List<string> englishPhrases = new List<string>();
        readonly Dictionary<string, string> commands = new Dictionary<string, string>();
        readonly HashSet<string> moves;

        public IEnumerable<string> MoveIds => moves;
        public IEnumerable<string> Phrases => phrases;
        public IEnumerable<string> EnglishPhrases => englishPhrases;

#if UNITY_5_3_OR_NEWER
        public GermanCommands(UnityEngine.TextAsset data) : this(data != null ? data.text : string.Empty) { }
        public GermanCommands(UnityEngine.TextAsset data, UnityEngine.TextAsset english)
            : this(data != null ? data.text : string.Empty, english != null ? english.text : null) { }
#endif

        public GermanCommands(string definitions, string english = null)
        {
            moves = Load(definitions, phrases);
            if (english != null && !moves.SetEquals(Load(english, englishPhrases)))
                throw new InvalidDataException("Sprachkataloge müssen dieselben Move-IDs enthalten.");
        }

        HashSet<string> Load(string definitions, List<string> vocabulary)
        {
            var ids = new HashSet<string>();
            var aliases = new HashSet<string>();
            foreach (var raw in definitions.Split('\n'))
            {
                var line = raw.Trim().TrimStart('\ufeff');
                if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) continue;
                var cells = line.Split('|');
                var id = cells[0].Trim();
                if (cells.Length < 2 || id.Length > 32 || !Regex.IsMatch(id, @"^[a-z][a-z0-9_]*\.[a-z][a-z0-9_]*$") || !ids.Add(id))
                    throw new InvalidDataException("Ungültige oder doppelte Move-ID im Sprachkatalog: " + id);

                for (int i = 1; i < cells.Length; i++)
                {
                    var phrase = Normalize(cells[i]);
                    var alias = phrase?.Replace("ß", "ss");
                    // "Kick" and "Block" are valid in both vocabularies, always for the same action.
                    if (string.IsNullOrEmpty(alias) || !aliases.Add(alias) ||
                        (commands.TryGetValue(alias, out var existing) && existing != id))
                        throw new InvalidDataException("Ungültiger oder mehrdeutiger Alias bei " + id + ": " + cells[i]);
                    commands[alias] = id;
                    vocabulary.Add(phrase); // Vosk distinguishes “reiß” and “reiss”.
                }
            }
            if (ids.Count == 0) throw new InvalidDataException("Sprachkatalog fehlt oder ist leer.");
            return ids;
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
