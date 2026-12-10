using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace UnturnedCommandAutocomplete
{
    internal struct PinyinSearch
    {
        private const string ResourceName = "CommandAutocomplete.Pinyin.tsv";
        private static readonly Lazy<Dictionary<int, string>> Readings =
            new Lazy<Dictionary<int, string>>(LoadReadings);

        // Prefer these word readings where a common resource name is ambiguous.
        private static readonly Dictionary<int, PinyinSearch> Phrases = new Dictionary<int, PinyinSearch>
        {
            { Pair('银', '行'), new PinyinSearch("yinhang", "yh") },
            { Pair('銀', '行'), new PinyinSearch("yinhang", "yh") },
            { Pair('重', '庆'), new PinyinSearch("chongqing", "cq") },
            { Pair('重', '慶'), new PinyinSearch("chongqing", "cq") },
            { Pair('重', '型'), new PinyinSearch("zhongxing", "zx") },
            { Pair('弹', '匣'), new PinyinSearch("danxia", "dx") },
            { Pair('彈', '匣'), new PinyinSearch("danxia", "dx") },
            { Pair('弹', '药'), new PinyinSearch("danyao", "dy") },
            { Pair('彈', '藥'), new PinyinSearch("danyao", "dy") },
            { Pair('子', '弹'), new PinyinSearch("zidan", "zd") },
            { Pair('子', '彈'), new PinyinSearch("zidan", "zd") },
            { Pair('音', '乐'), new PinyinSearch("yinyue", "yy") },
            { Pair('音', '樂'), new PinyinSearch("yinyue", "yy") }
        };

        private readonly string full, initials;

        private PinyinSearch(string full, string initials)
        {
            this.full = full;
            this.initials = initials;
        }

        private static int Pair(char first, char second)
        {
            return (first << 16) | second;
        }

        private static Dictionary<int, string> LoadReadings()
        {
            var readings = new Dictionary<int, string>();
            using (var stream = typeof(PinyinSearch).Assembly.GetManifestResourceStream(ResourceName))
            using (var reader = new StreamReader(stream))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    int separator = line.IndexOf('\t');
                    int code = int.Parse(line.Substring(0, separator), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    readings.Add(code, line.Substring(separator + 1));
                }
            }
            return readings;
        }

        internal static PinyinSearch FromName(string name)
        {
            string text = Suggestion.Normalize(name);
            bool mayHaveHan = false;
            foreach (char ch in text)
            {
                if (ch == '〇' || ch >= '\u3400')
                {
                    mayHaveHan = true;
                    break;
                }
            }
            if (!mayHaveHan) return default(PinyinSearch);

            var full = new StringBuilder(text.Length);
            var initials = new StringBuilder(text.Length);
            bool hasReading = false;
            var readings = Readings.Value;
            int index = 0;
            while (index < text.Length)
            {
                PinyinSearch phrase;
                if (index + 1 < text.Length && Phrases.TryGetValue(Pair(text[index], text[index + 1]), out phrase))
                {
                    full.Append(phrase.full);
                    initials.Append(phrase.initials);
                    hasReading = true;
                    index += 2;
                    continue;
                }

                int code = char.ConvertToUtf32(text, index);
                string reading;
                if (readings.TryGetValue(code, out reading))
                {
                    full.Append(reading);
                    initials.Append(reading[0]);
                    hasReading = true;
                }
                else if (IsAsciiLetter(code) || IsAsciiDigit(code))
                {
                    full.Append((char)code);
                    initials.Append((char)code);
                }
                else if (char.IsLetter(text, index))
                {
                    // Keep a boundary through a letter without a known reading.
                    full.Append(' ');
                    initials.Append(' ');
                }
                index += code > char.MaxValue ? 2 : 1;
            }
            return hasReading ? new PinyinSearch(full.ToString(), initials.ToString()) : default(PinyinSearch);
        }

        internal static string NormalizeQuery(string query)
        {
            bool hasLetter = false;
            StringBuilder compact = null;
            for (int i = 0; i < query.Length; i++)
            {
                char ch = query[i];
                if (IsAsciiLetter(ch) || IsAsciiDigit(ch))
                {
                    hasLetter |= IsAsciiLetter(ch);
                    if (compact != null) compact.Append(ch);
                }
                else if (char.IsWhiteSpace(ch) || ch == '\'' || ch == 'ü')
                {
                    if (compact == null) compact = new StringBuilder(query.Length).Append(query, 0, i);
                    if (ch == 'ü')
                    {
                        compact.Append('v');
                        hasLetter = true;
                    }
                }
                else return null;
            }
            return hasLetter ? (compact == null ? query : compact.ToString()) : null;
        }

        internal int Score(string query)
        {
            if (full == null || query == null) return 99;
            if (full == query) return 3;
            if (query.Length < 2) return 99;
            if (full.StartsWith(query, StringComparison.Ordinal)) return 4;
            if (full.IndexOf(query, StringComparison.Ordinal) >= 0) return 5;
            if (initials == query) return 6;
            return initials.StartsWith(query, StringComparison.Ordinal) ? 7 : 99;
        }

        private static bool IsAsciiLetter(int code)
        {
            return code >= 'a' && code <= 'z';
        }

        private static bool IsAsciiDigit(int code)
        {
            return code >= '0' && code <= '9';
        }
    }
}
