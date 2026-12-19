
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region place for your methods (4+)

        public string Reverse(string text, int start, int end)
        {
            char[] chars = text.ToCharArray();

            while (start < end)
            {
                char temp = chars[start];
                chars[start] = chars[end];
                chars[end] = temp;

                start++;
                end--;
            }

            return new string(chars);
        }

        public string[] GetWords(string text)
        {
            return Regex.Matches(text, @"[\p{L}`'\-’]+")
                .Cast<Match>()
                .Select(m => m.Value)
                .ToArray();
        }

        public string AddSpaces(string input, int lineSize)
        {
            string[] parts = input.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries
            );

            if (parts.Length <= 1)
                return input;

            int letters = parts.Sum(w => w.Length);
            int gaps = parts.Length - 1;
            int spaces = lineSize - letters;

            if (spaces < gaps)
                return input;

            int minimum = spaces / gaps;
            int extra = spaces % gaps;

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < parts.Length; i++)
            {
                result.Append(parts[i]);

                if (i < gaps)
                {
                    int count = minimum;

                    if (i < extra)
                        count++;

                    result.Append(' ', count);
                }
            }

            return result.ToString();
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            List<char> codes = new List<char>();

            for (int i = 32; i <= 126 && codes.Count < n; i++)
            {
                char c = (char)i;

                if (!text.Contains(c))
                    codes.Add(c);
            }

            return codes.ToArray();
        }

        private bool IsLetterPair(char first, char second)
        {
            return char.IsLetter(first) && char.IsLetter(second);
        }

        private string[] GetSentences(string text)
        {
            return Regex.Split(text, @"(?<=[.!?])\s*")
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .ToArray();
        }

        private bool IsWordCharacter(char c)
        {
            return char.IsLetter(c) ||
                   c == '-' ||
                   c == '`' ||
                   c == '\'' ||
                   c == '’';
        }

        #endregion

        public string Task1(string text)
        {
            string answer = text;
            int start = 0;

            while (start < answer.Length)
            {
                if (IsWordCharacter(answer[start]))
                {
                    int end = start;

                    while (end + 1 < answer.Length &&
                           IsWordCharacter(answer[end + 1]))
                    {
                        end++;
                    }

                    answer = Reverse(answer, start, end);
                    start = end + 1;
                }
                else
                {
                    start++;
                }
            }

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            if (string.IsNullOrWhiteSpace(text))
                return Array.Empty<string>();

            string[] words = Regex.Split(text.Trim(), @"\s+");

            List<string> lines = new List<string>();
            List<string> current = new List<string>();

            int length = 0;

            foreach (string word in words)
            {
                if (current.Count > 0 &&
                    length + word.Length + current.Count > lineSize)
                {
                    lines.Add(AddSpaces(
                        string.Join(" ", current),
                        lineSize
                    ));

                    current.Clear();
                    length = 0;
                }

                current.Add(word);
                length += word.Length;
            }

            if (current.Count > 0)
            {
                lines.Add(AddSpaces(
                    string.Join(" ", current),
                    lineSize
                ));
            }

            return lines.ToArray();
        }

        public string Task3(
            string text,
            int n,
            out (string, char)[] table)
        {
            Dictionary<string, int> frequency =
                new Dictionary<string, int>();

            Dictionary<string, int> firstPosition =
                new Dictionary<string, int>();

            for (int i = 0; i < text.Length - 1; i++)
            {
                if (!IsLetterPair(text[i], text[i + 1]))
                    continue;

                string pair = text.Substring(i, 2);

                if (!frequency.ContainsKey(pair))
                {
                    frequency[pair] = 0;
                    firstPosition[pair] = i;
                }

                frequency[pair]++;
            }

            var selected = frequency
                .OrderByDescending(p => p.Value)
                .ThenBy(p => firstPosition[p.Key])
                .Take(Math.Max(0, n))
                .ToList();

            char[] codes = GetUnmatchedCodes(text, selected.Count);

            int count = Math.Min(selected.Count, codes.Length);

            table = new (string, char)[count];

            Dictionary<string, char> replacements =
                new Dictionary<string, char>();

            for (int i = 0; i < count; i++)
            {
                table[i] = (selected[i].Key, codes[i]);
                replacements[selected[i].Key] = codes[i];
            }

            StringBuilder result = new StringBuilder();

            int index = 0;

            while (index < text.Length)
            {
                if (index + 1 < text.Length &&
                    IsLetterPair(text[index], text[index + 1]))
                {
                    string pair = text.Substring(index, 2);

                    if (replacements.ContainsKey(pair))
                    {
                        result.Append(replacements[pair]);
                        index += 2;
                        continue;
                    }
                }

                result.Append(text[index]);
                index++;
            }

            return result.ToString();
        }

        public int[,] Task4(string text)
        {
            string[] words = GetWords(text);

            string vowels = "аеёиоуыэюяaeiouy";

            Dictionary<int, int> frequency =
                new Dictionary<int, int>();

            int max = 0;

            foreach (string word in words)
            {
                int syllables = word.Count(
                    c => vowels.Contains(
                        char.ToLowerInvariant(c)
                    )
                );

                if (syllables == 0)
                    syllables = 1;

                if (!frequency.ContainsKey(syllables))
                    frequency[syllables] = 0;

                frequency[syllables]++;

                max = Math.Max(max, syllables);
            }

            int[,] answer = new int[max, 2];

            for (int i = 1; i <= max; i++)
            {
                answer[i - 1, 0] = i;

                answer[i - 1, 1] =
                    frequency.ContainsKey(i) ? frequency[i] : 0;
            }

            return answer;
        }

        public int Task5(
            char[][] symbols,
            ref string[][] words,
            out string[] texts)
        {
            texts = new string[symbols.Length];

            if (words == null || words.Length != symbols.Length)
            {
                words = new string[symbols.Length][];
            }

            int answer = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                string text = new string(symbols[i]);

                string[] sentences = GetSentences(text);

                texts[i] = string.Join("\n", sentences);

                string[] foundWords = GetWords(text)
                    .Select(w => w.ToLowerInvariant())
                    .Distinct()
                    .ToArray();

                List<string> existing = words[i] == null
                    ? new List<string>()
                    : words[i].ToList();

                HashSet<string> known = new HashSet<string>(
                    existing.Select(w => w.ToLowerInvariant())
                );

                foreach (string word in foundWords)
                {
                    if (known.Add(word))
                    {
                        existing.Add(word);
                        answer++;
                    }
                }

                words[i] = existing.ToArray();
            }

            return answer;
        }
    }
}
