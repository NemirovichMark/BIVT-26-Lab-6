using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class White
    {
        #region place for your methods (2+)

        private const string PartPattern = @"(?:-?\d|\p{L})[\p{L}\d]*(?:[-'`]+[\p{L}\d]+)*";

        public bool IsWord(string word)
        {
            return Regex.IsMatch(word, @"\p{L}") && !Regex.IsMatch(word, @"\d");
        }

        public string[] GetWords(string text)
        {
            MatchCollection parts = Regex.Matches(text, PartPattern);
            string[] words = new string[parts.Count];
            int n = 0;

            foreach (Match part in parts)
            {
                if (IsWord(part.Value))
                {
                    words[n] = part.Value;
                    n++;
                }
            }

            Array.Resize(ref words, n);
            return words;
        }

        public int ConvertCharToInt(char digit)
        {
            return digit - '0';
        }

        #endregion

        public double Task1(string text)
        {
            string s = Regex.Replace(text, @"(?<=\d)\.(?=\d)", "");
            int n = Regex.Matches(s, @"[.!?]+").Count;
            if (n == 0)
                return 0;

            int words = GetWords(text).Length;
            string other = Regex.Replace(text, PartPattern, "");
            int m = Regex.Matches(other, @"\p{P}").Count;

            return (double)(words + m) / n;
        }

        public int Task2(string text, int vowels)
        {
            int answer = 0;

            foreach (string word in GetWords(text))
            {
                int n = Regex.Matches(word, @"[аеёиоуыэюяaeiouy]", RegexOptions.IgnoreCase).Count;
                if (n == 0)
                    n = 1;

                if (n == vowels)
                    answer++;
            }

            return answer;
        }

        public string Task3(string text, string[,] table)
        {
            return Regex.Replace(text, PartPattern, part =>
            {
                string word = part.Value;
                if (IsWord(word))
                {
                    for (int i = 0; i < table.GetLength(0); i++)
                    {
                        if (word == table[i, 0])
                            return table[i, 1];
                    }
                }

                return word;
            });
        }

        public int Task4(string text)
        {
            int sum = 0;

            foreach (char c in text)
            {
                if (c >= '0' && c <= '9')
                    sum += ConvertCharToInt(c);
            }

            return sum;
        }

        public int Task5(char[][] symbols, out char[][] letters)
        {
            letters = new char[symbols.Length][];
            int max = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                string row = Regex.Replace(new string(symbols[i]), @"[^\p{L}]", "");
                letters[i] = row.Distinct().ToArray();
                max = Math.Max(max, letters[i].Length);
            }

            return max;
        }
    }
}
