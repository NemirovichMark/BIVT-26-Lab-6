using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region Methods
        public string Reverse(string text, int start, int end)
        {
            return text.Substring(0, start)
                + new string(text.Substring(start, end - start + 1).Reverse().ToArray())
                + text.Substring(end + 1);
        }

        public string AddSpaces(string input, int lineSize)
        {
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (words.Length <= 1)
                return string.Join(" ", words);

            int gaps = words.Length - 1;
            int totalSpaces = Math.Max(gaps, lineSize - words.Sum(word => word.Length));

            int spaces = totalSpaces / gaps;
            int extraSpaces = totalSpaces % gaps;

            return string.Concat(words.Select((word, i) =>
                i == words.Length - 1
                    ? word
                    : word + new string(' ', spaces + (i < extraSpaces ? 1 : 0))));
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            return Enumerable.Range(32, 95)
                .Select(code => (char)code)
                .Where(symbol => !text.Contains(symbol))
                .Take(n)
                .ToArray();
        }

        public string[] GetWords(string text)
        {
            return Regex.Matches(text, @"[\p{L}\d'\x60-]+")
                .Cast<Match>()
                .Select(match => match.Value)
                .Where(IsWord)
                .ToArray();
        }

        private bool IsWord(string word)
        {
            return Regex.IsMatch(word, @"\A[\p{L}'\x60-]+\z")
                && Regex.IsMatch(word, @"\p{L}");
        }

        private int CountSyllables(string word)
        {
            string vowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";
            return Math.Max(1, word.Count(symbol => vowels.Contains(symbol)));
        }

        private string FormatSentences(string text)
        {
            text = text.Trim();

            return Regex.Replace(text, @"((?<!\d)\.|\.(?!\d)|[!?])[.!?]*[""»”')\]]*\s*",
                match => match.Value.TrimEnd()
                    + (match.Index + match.Length < text.Length ? Environment.NewLine : ""));
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            answer = string.Concat(
                Regex.Split(text, @"([\p{L}\d'\x60-]+)")
                    .Select(word => IsWord(word)
                        ? Reverse(word, 0, word.Length - 1)
                        : word));

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] lines = new string[words.Length];

            int count = 0;
            string line = "";

            foreach (string word in words)
            {
                if (line.Length > 0 && line.Length + 1 + word.Length > lineSize)
                {
                    lines[count++] = AddSpaces(line, lineSize);
                    line = "";
                }

                line = line.Length == 0 ? word : line + " " + word;
            }

            if (line.Length > 0)
                lines[count++] = line;

            answer = lines.Take(count).ToArray();

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            string[] pairs = Regex.Matches(text, @"(?=(\p{L}{2}))")
                .Cast<Match>()
                .Select(match => match.Groups[1].Value)
                .GroupBy(pair => pair)
                .OrderByDescending(group => group.Count())
                .Take(n)
                .Select(group => group.Key)
                .ToArray();

            char[] codes = GetUnmatchedCodes(text, n);
            table = pairs.Zip(codes, (pair, code) => (pair, code)).ToArray();

            answer = table.Aggregate(text, (current, item) =>
                current.Replace(item.Item1, item.Item2.ToString()));

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            int[] syllables = GetWords(text)
                .Select(CountSyllables)
                .ToArray();

            int maxSyllables = syllables.DefaultIfEmpty(0).Max();

            answer = new int[maxSyllables, 2];

            for (int i = 0; i < maxSyllables; i++)
                answer[i, 0] = i + 1;

            foreach (int count in syllables)
                answer[count - 1, 1]++;

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            texts = new string[symbols.Length];
            Array.Resize(ref words, symbols.Length);

            for (int i = 0; i < symbols.Length; i++)
            {
                string text = new string(symbols[i]);
                texts[i] = FormatSentences(text);

                string[] oldWords = (words[i] ?? Array.Empty<string>())
                    .Select(word => word.ToLowerInvariant())
                    .Distinct()
                    .ToArray();

                string[] newWords = GetWords(text)
                    .Select(word => word.ToLowerInvariant())
                    .Except(oldWords)
                    .ToArray();

                words[i] = oldWords.Concat(newWords).ToArray();
                answer += newWords.Length;
            }

            return answer;
        }
    }
}
