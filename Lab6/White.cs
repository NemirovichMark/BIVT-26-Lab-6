using System;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class White
    {
        #region  place for your methods (2+)
        private const string PartPattern = @"(?:-?\d|\p{L})[\p{L}\d]*(?:[-'`]+[\p{L}\d]+)*";
        private bool IsWord(string part)
        {
            return !Regex.IsMatch(part, @"\d");
        }
        public string[] GetWords(string text)
        {
            MatchCollection parts = Regex.Matches(text, PartPattern);
            string[] words = new string[parts.Count];
            int count = 0;
            foreach (Match part in parts)
            {
                if (IsWord(part.Value))
                {
                    words[count] = part.Value;
                    count++;
                }
            }
            Array.Resize(ref words, count);
            return words;
        }
        public int ConvertCharToInt(char digit)
        {
            return digit - '0';
        }

        #endregion

        public double Task1(string text)
        {
            double answer = 0;

            // code here
            string sentencesText = Regex.Replace(text, @"(?<=\d)\.(?=\d)", "");
            int sentences = Regex.Matches(sentencesText, @"[.!?]+").Count;
            if (sentences == 0)
                return 0;
            int words = GetWords(text).Length;
            string rest = Regex.Replace(text, PartPattern, "");
            int marks = Regex.Matches(rest, @"\p{P}").Count;
            return (double)(words + marks) / sentences;

            // end

            return answer;
        }
        public int Task2(string text, int vowels)
        {
            int answer = 0;

            // code here
            const string vowelLetters = "аеёиоуыэюяaeiouyАЕЁИОУЫЭЮЯAEIOUY";

            foreach (string word in GetWords(text))
            {
                int syllables = 0;

                foreach (char letter in word)
                {
                    if (Enumerable.Contains(vowelLetters, letter))
                        syllables++;
                }

                if (syllables == 0)
                    syllables = 1;

                if (syllables == vowels)
                    answer++;
            }


            // end

            return answer;
        }
        public string Task3(string text, string[,] table)
        {
            string answer = null;

            // code here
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


            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;

            // code here
            int sum = 0;
            foreach (char symbol in text)
            {
                if (symbol >= '0' && symbol <= '9')
                    sum += ConvertCharToInt(symbol);
            }
            return sum;


            // end

            return answer;
        }
        public int Task5(char[][] symbols, out char[][] letters)
        {
            int answer = 0;
            letters = null;

            // code here
            letters = new char[symbols.Length][];
            int max = 0;
            for (int i = 0; i < symbols.Length; i++)
            {
                string row = Regex.Replace(new string(symbols[i]), @"[^\p{L}]", "");
                letters[i] = row.Distinct().ToArray();
                max = Math.Max(max, letters[i].Length);
            }
            return max;


            // end

            return answer;
        }
    }
}
