using System;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)

        public const string TokenPattern = @"[\p{L}\d\-'`]+";

        public bool IsWord(string token)
        {
            return token.Any(char.IsLetter) && !token.Any(char.IsDigit);
        }

        public string[] GetWords(string text)
        {
            return Regex.Matches(text, TokenPattern)
                        .Select(m => m.Value)
                        .Where(IsWord)
                        .ToArray();
        }

        public string Reverse(string text, int start, int end)
        {
            if (start < 0 || end >= text.Length || start >= end)
            {
                return text;
            }
            string reversed = new string(text.Substring(start, end - start + 1).Reverse().ToArray());
            return text.Substring(0, start) + reversed + text.Substring(end + 1);
        }

        public string AddSpaces(string input, int lineSize)
        {
            string[] words = input.Split(' ');
            if (words.Length < 2 || input.Length >= lineSize)
            {
                return input;
            }

            int gaps = words.Length - 1;
            int spaces = lineSize - words.Sum(w => w.Length);
            int basis = spaces / gaps;
            int extra = spaces % gaps;

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < words.Length; i++)
            {
                sb.Append(words[i]);
                if (i < gaps)
                    sb.Append(' ', basis + (i < extra ? 1 : 0));
            }
            return sb.ToString();
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            return Enumerable.Range(32, 95)
                             .Select(code => (char)code)
                             .Where(c => !text.Contains(c))
                             .Take(Math.Max(n, 0))
                             .ToArray();
        }

        public string[] SplitIntoLines(string text, int lineSize)
        {
            return text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                       .Aggregate(new string[0], (lines, word) =>
                           lines.Length > 0 && lines[lines.Length - 1].Length + 1 + word.Length <= lineSize
                               ? lines.Take(lines.Length - 1).Append(lines[lines.Length - 1] + " " + word).ToArray()
                               : lines.Append(word).ToArray());
        }

        public string[] GetTopPairs(string text, int n)
        {
            return Enumerable.Range(0, Math.Max(text.Length - 1, 0))
                             .Where(i => char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                             .Select(i => new { Pair = text.Substring(i, 2), Index = i })
                             .GroupBy(x => x.Pair)
                             .OrderByDescending(g => g.Count())
                             .ThenBy(g => g.First().Index)
                             .Select(g => g.Key)
                             .Take(Math.Max(n, 0))
                             .ToArray();
        }

        public int CountSyllables(string word)
        {
            return Math.Max(word.Count(c => "аеёиоуыэюяaeiouy".Contains(char.ToLowerInvariant(c))), 1);
        }

       public string RestoreText(char[] symbols)
        {
            return string.Join("\r\n",
                Regex.Matches(new string(symbols), @"(?:[^.!?]|(?<=\d)\.(?=\d))*[.!?]+|(?:[^.!?]|(?<=\d)\.(?=\d))+")
                     .Cast<Match>()
                     .Select(m => m.Value.Trim())
                     .Where(s => s.Length > 0));
        }

        public string[] GetDistinctWords(string text)
        {
            return GetWords(text).Select(w => w.ToLowerInvariant()).Distinct().ToArray();
        }

        public string[] MergeWords(string[] existing, string[] distinct)
        {
            string[] lower = existing.Select(w => w.ToLowerInvariant()).ToArray();
            return existing.Concat(distinct.Where(w => !lower.Contains(w))).ToArray();
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            answer = Regex.Replace(text, TokenPattern,
                                   m => IsWord(m.Value) ? Reverse(m.Value, 0, m.Value.Length - 1) : m.Value);
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            string[] lines = SplitIntoLines(text, lineSize);
            answer = lines.Select((line, i) => i < lines.Length - 1 ? AddSpaces(line, lineSize) : line)
                          .ToArray();
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            string[] pairs = GetTopPairs(text, n);
            char[] codes = GetUnmatchedCodes(text, pairs.Length);

            table = pairs.Zip(codes, (pair, code) => (pair, code)).ToArray();
            answer = table.Aggregate(text, (current, row) => current.Replace(row.Item1, row.Item2.ToString()));
            // end

            return answer;
        }
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            int[] syllables = GetWords(text).Select(CountSyllables).ToArray();
            int max = syllables.Any() ? syllables.Max() : 0;

            answer = new int[max, 2];
            for (int k = 1; k <= max; k++)
            {
                answer[k - 1, 0] = k;
                answer[k - 1, 1] = syllables.Count(s => s == k);
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            string[][] source = words;
            string[] restored = symbols.Select(RestoreText).ToArray();
            texts = restored;

            string[][] before = symbols.Select((s, i) => i < source.Length && source[i] != null
                                                         ? source[i]
                                                         : new string[0]).ToArray();
            string[][] after = before.Select((list, i) => MergeWords(list, GetDistinctWords(restored[i]))).ToArray();

            answer = after.Zip(before, (a, b) => a.Length - b.Length).Sum();

            if (words.Length == after.Length)
            {
                Array.Copy(after, words, after.Length);
            }
            else
            {
                words = after;
            }
            // end

            return answer;
        }
    }
}

