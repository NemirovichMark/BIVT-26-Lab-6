using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region Methods

        private const string WordPattern = @"\b\p{L}+([-'`]\p{L}+)*\b";

        public string Reverse(string text, int start, int end)
        {
            char[] letters = text.ToCharArray();
            Array.Reverse(letters, start, end - start + 1);
            return new string(letters);
        }

        public string AddSpaces(string input, int lineSize)
        {
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length < 2)
                return input.Trim();

            int gaps = words.Length - 1;
            int spaces = lineSize - string.Join("", words).Length;
            if (spaces <= gaps)
                return string.Join(" ", words);

            StringBuilder line = new StringBuilder(words[0]);
            for (int i = 0; i < gaps; i++)
            {
                int count = spaces / gaps;
                if (i < spaces % gaps)
                    count++;

                line.Append(' ', count);
                line.Append(words[i + 1]);
            }

            return line.ToString();
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            StringBuilder codes = new StringBuilder();
            for (int i = 32; i <= 126 && codes.Length < n; i++)
            {
                char code = (char)i;
                if (!text.Contains(code))
                    codes.Append(code);
            }

            return codes.ToString().ToCharArray();
        }

        public string[] GetWords(string text)
        {
            MatchCollection matches = Regex.Matches(text, WordPattern);
            string[] words = new string[matches.Count];
            for (int i = 0; i < matches.Count; i++)
                words[i] = matches[i].Value;

            return words;
        }

        private int CountSyllables(string word)
        {
            string vowels = "аеёиоуыэюяaeiouy";
            int count = 0;
            foreach (char letter in word.ToLowerInvariant())
            {
                if (vowels.Contains(letter))
                    count++;
            }

            return Math.Max(1, count);
        }

        #endregion

        public string Task1(string text)
        {
            StringBuilder answer = new StringBuilder();
            int position = 0;
            foreach (Match word in Regex.Matches(text, WordPattern))
            {
                answer.Append(text, position, word.Index - position);
                answer.Append(Reverse(word.Value, 0, word.Length - 1));
                position = word.Index + word.Length;
            }

            answer.Append(text, position, text.Length - position);
            return answer.ToString();
        }

        public string[] Task2(string text, int lineSize)
        {
            if (lineSize <= 0)
                return Array.Empty<string>();

            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] answer = new string[words.Length];
            int count = 0;
            string line = "";

            foreach (string word in words)
            {
                if (line.Length > 0 && line.Length + 1 + word.Length > lineSize)
                {
                    answer[count] = AddSpaces(line, lineSize);
                    count++;
                    line = "";
                }

                if (line.Length > 0)
                    line += " ";

                line += word;
            }

            if (line.Length > 0)
            {
                answer[count] = line;
                count++;
            }

            Array.Resize(ref answer, count);
            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            char[] codes = GetUnmatchedCodes(text, n);
            MatchCollection matches = Regex.Matches(text, @"(?=(\p{L}{2}))");
            string[] pairs = matches
                .GroupBy(match => match.Groups[1].Value)
                .OrderByDescending(group => group.Count())
                .Take(codes.Length)
                .Select(group => group.Key)
                .ToArray();

            table = new (string, char)[pairs.Length];
            string answer = text;
            for (int i = 0; i < pairs.Length; i++)
            {
                table[i] = (pairs[i], codes[i]);
                answer = answer.Replace(pairs[i], new string(codes[i], 1));
            }

            return answer;
        }

        public int[,] Task4(string text)
        {
            string[] words = GetWords(text);
            int[] syllables = new int[words.Length];
            int maximum = 0;
            for (int i = 0; i < words.Length; i++)
            {
                syllables[i] = CountSyllables(words[i]);
                maximum = Math.Max(maximum, syllables[i]);
            }

            int[,] answer = new int[maximum, 2];
            for (int i = 0; i < maximum; i++)
                answer[i, 0] = i + 1;

            foreach (int count in syllables)
                answer[count - 1, 1]++;

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = new string[symbols.Length];
            Array.Resize(ref words, symbols.Length);

            for (int i = 0; i < symbols.Length; i++)
            {
                string text = new string(symbols[i]);
                texts[i] = Regex.Replace(text, @"(?<=[.!?])\s+", Environment.NewLine);

                if (words[i] == null)
                    words[i] = Array.Empty<string>();

                string[] articleWords = GetWords(text.ToLowerInvariant());
                string[] newWords = articleWords.Except(words[i]).ToArray();
                answer += newWords.Length;
                words[i] = words[i].Concat(newWords).ToArray();
            }

            return answer;
        }
    }
}
