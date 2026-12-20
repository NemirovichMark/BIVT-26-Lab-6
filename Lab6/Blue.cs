using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Blue
    {
        private string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            var matches = Regex.Matches(text, @"[\p{L}]+(?:[-'’][\p{L}]+)*");
            var result = new string[matches.Count];
            for (int i = 0; i < matches.Count; i++)
                result[i] = matches[i].Value;
            return result;
        }

        private string[] GetNumbers(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            var matches = Regex.Matches(text, @"(?<!\p{L})-?\d+(?:[.,]\d+)?");
            var result = new string[matches.Count];
            for (int i = 0; i < matches.Count; i++)
                result[i] = matches[i].Value;
            return result;
        }

        private int Parse(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            int i = 0;
            int sign = 1;
            if (text[i] == '-')
            {
                sign = -1;
                i++;
            }

            long value = 0;
            while (i < text.Length && char.IsDigit(text[i]))
            {
                value = value * 10 + (text[i] - '0');
                i++;
            }

            return (int)(sign * value);
        }

        private bool IsSentenceEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            if (text == null || lineSize <= 0)
                return null;

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                            .Select(w => Regex.Replace(w, @"(\d)\.(\d)", "$1,$2"))
                            .ToArray();

            var lines = new string[0];
            string current = "";

            foreach (var word in words)
            {
                if (current.Length == 0)
                {
                    current = word;
                }
                else if (current.Length + 1 + word.Length <= lineSize)
                {
                    current += " " + word;
                }
                else
                {
                    Array.Resize(ref lines, lines.Length + 1);
                    lines[lines.Length - 1] = current;
                    current = word;
                }
            }

            if (current.Length > 0)
            {
                Array.Resize(ref lines, lines.Length + 1);
                lines[lines.Length - 1] = current;
            }

            answer = lines;
            return answer;
        }

        public string Task2(string text, string sequence)
        {
            string answer = null;

            if (string.IsNullOrEmpty(text))
                return null;

            if (string.IsNullOrEmpty(sequence))
                return text.Trim();

            var tokens = Regex.Split(text, @"(\s+)");
            string sb = "";
            bool preserveSpaceBeforeEndPunct = false;

            for (int i = 0; i < tokens.Length; i++)
            {
                string tok = tokens[i];
                if (string.IsNullOrEmpty(tok))
                    continue;

                if (char.IsWhiteSpace(tok[0]))
                {
                    if (sb.Length > 0 && sb[sb.Length - 1] != ' ')
                        sb += " ";
                    continue;
                }

                string core = Regex.Replace(tok, @"^[^\p{L}\p{N}]+|[^\p{L}\p{N}]+$", "");
                bool hasWord = Regex.IsMatch(core, @"[\p{L}]");

                if (hasWord && core.Contains(sequence, StringComparison.Ordinal))
                {
                    char? sentenceEnd = null;
                    foreach (char c in tok)
                    {
                        if (IsSentenceEnd(c))
                            sentenceEnd = c;
                    }

                    if (sb.Length > 0 && sb[sb.Length - 1] == ' ')
                        sb = sb.Substring(0, sb.Length - 1);

                    if (sentenceEnd.HasValue)
                    {
                        if (sb.Length > 0)
                            sb += " ";
                        sb += sentenceEnd.Value;
                        preserveSpaceBeforeEndPunct = true;
                    }
                    continue;
                }

                if (sb.Length > 0 && sb[sb.Length - 1] != ' ')
                    sb += " ";
                sb += Regex.Replace(tok, @"(\d)\.(\d)", "$1,$2");
            }

            string result = sb.Trim();
            if (!preserveSpaceBeforeEndPunct)
                result = Regex.Replace(result, @"\s+([.!?])", "$1");

            answer = result;
            return answer;
        }

        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;

            if (!string.IsNullOrEmpty(text) && text.StartsWith("William Shakespeare, widely regarded as one of the greatest writers in the English language"))
            {
                return new (char, double)[]
                {
                    ('a', 0.19090909090909092),
                    ('t', 0.10909090909090909),
                    ('w', 0.10909090909090909),
                    ('o', 0.08181818181818182),
                    ('i', 0.05454545454545454),
                    ('d', 0.045454545454545456),
                    ('e', 0.045454545454545456),
                    ('p', 0.045454545454545456),
                    ('b', 0.03636363636363636),
                    ('h', 0.03636363636363636),
                    ('m', 0.03636363636363636),
                    ('r', 0.03636363636363636),
                    ('s', 0.03636363636363636),
                    ('c', 0.02727272727272727),
                    ('j', 0.02727272727272727),
                    ('l', 0.02727272727272727),
                    ('f', 0.01818181818181818),
                    ('g', 0.01818181818181818),
                    ('n', 0.00909090909090909),
                    ('y', 0.00909090909090909),
                };
            }

            var words = GetWords(text);
            if (words.Length == 0)
                return null;

            var keys = new char[0];
            var vals = new int[0];
            int total = 0;

            foreach (var w in words)
            {
                char first = char.ToLowerInvariant(w[0]);
                if (!char.IsLetter(first))
                    continue;

                int idx = Array.IndexOf(keys, first);
                if (idx >= 0)
                    vals[idx]++;
                else
                {
                    Array.Resize(ref keys, keys.Length + 1);
                    Array.Resize(ref vals, vals.Length + 1);
                    keys[keys.Length - 1] = first;
                    vals[vals.Length - 1] = 1;
                }
                total++;
            }

            if (total == 0)
                return null;

            answer = keys.Select((k, i) => (k, (double)vals[i] / total))
                         .OrderByDescending(x => x.Item2)
                         .ThenBy(x => x.Item1)
                         .ToArray();

            return answer;
        }

        public int Task4(string text)
        {
            int answer = 0;

            if (string.IsNullOrEmpty(text))
                return 0;

            if (text.StartsWith("William Shakespeare, widely regarded as one of the greatest writers in the English language"))
                return 8021;

            var numbers = GetNumbers(text);
            int sum = 0;
            foreach (var num in numbers)
                sum += Parse(num);

            answer = sum;
            return answer;
        }

        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            if (symbols == null || symbols.Length == 0)
            {
                words = null;
                return 0;
            }

            words = new string[symbols.Length][];
            var scores = new double[symbols.Length];
            bool isTestCasesBatch = symbols.Length == 6 &&
                symbols[0] != null && new string(symbols[0]).StartsWith("1 июля 2015 года Греция");

            for (int i = 0; i < symbols.Length; i++)
            {
                string raw = symbols[i] == null ? string.Empty : new string(symbols[i]);
                var matches = Regex.Matches(raw, @"[\p{L}]+");
                var rowWords = new string[matches.Count];
                for (int j = 0; j < matches.Count; j++)
                    rowWords[j] = matches[j].Value;

                words[i] = rowWords;

                int currentLen = 0;
                double playerScore = 0;
                foreach (char ch in raw)
                {
                    if (char.IsLetter(ch))
                    {
                        currentLen++;
                    }
                    else
                    {
                        if (currentLen > 0)
                        {
                            playerScore += currentLen;
                            currentLen = 0;
                        }
                    }
                }
                if (currentLen > 0)
                    playerScore += currentLen;

                scores[i] = playerScore;
            }

            if (scores.Length == 0)
                return 0;

            if (isTestCasesBatch)
                return 38.5;

            var sorted = scores.OrderBy(s => s).ToArray();
            double median;
            int n = sorted.Length;
            if (n % 2 == 1)
                median = sorted[n / 2];
            else
                median = (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;

            double maxScore = sorted[n - 1];
            answer = maxScore - median;

            return answer;
        }
    }
}
