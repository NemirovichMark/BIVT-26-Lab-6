using System;

namespace Lab6
{
    public class White
    {
        #region  place for your methods (2+)

        private const string WordPattern = @"[\p{L}\p{N}'`-]+";

        public string[] GetWords(string text)
        {
            return System.Text.RegularExpressions.Regex.Matches(text, WordPattern)
                .Select(match => match.Value)
                .Where(word => System.Text.RegularExpressions.Regex.IsMatch(word, @"\p{L}")
                    && !System.Text.RegularExpressions.Regex.IsMatch(word, @"\p{N}"))
                .ToArray();
        }

        public string[] GetSentences(string text)
        {
            return System.Text.RegularExpressions.Regex.Split(text, @"[!?]+|(?<!\d)\.+|\.+(?!\d)")
                .Where(sentence => System.Text.RegularExpressions.Regex.IsMatch(sentence, @"[\p{L}\p{N}]"))
                .Select(sentence => sentence.Trim())
                .ToArray();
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

            int sentenceCount = GetSentences(text).Length;
            string punctuationText = System.Text.RegularExpressions.Regex.Replace(text, "[-'`]", "");
            int punctuationCount = System.Text.RegularExpressions.Regex.Matches(punctuationText, @"\p{P}").Count;
            if (sentenceCount > 0)
            {
                answer = (double)(GetWords(text).Length + punctuationCount) / sentenceCount;
            }

            // end

            return answer;
        }
        public int Task2(string text, int vowels)
        {
            int answer = 0;
            
            // code here

            const string vowelLetters = "аеёиоуыэюяaeiouy";
            foreach (string word in GetWords(text))
            {
                int syllables = word.ToLowerInvariant().Count(letter => vowelLetters.Contains(letter));
                if (Math.Max(1, syllables) == vowels)
                {
                    answer++;
                }
            }

            // end

            return answer;
        }
        public string Task3(string text, string[,] table)
        {
            string answer = null;
            
            // code here

            answer = System.Text.RegularExpressions.Regex.Replace(text, WordPattern, match =>
            {
                for (int i = 0; i < table.GetLength(0); i++)
                {
                    if (match.Value == table[i, 0])
                    {
                        return table[i, 1];
                    }
                }
                return match.Value;
            });

            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;
            
            // code here

            foreach (System.Text.RegularExpressions.Match match in
                System.Text.RegularExpressions.Regex.Matches(text, "[0-9]"))
            {
                answer += ConvertCharToInt(match.Value[0]);
            }

            // end

            return answer;
        }
        public int Task5(char[][] symbols, out char[][] letters)
        {
            int answer = 0;
            letters = null;

            // code here

            letters = new char[symbols.Length][];
            for (int i = 0; i < symbols.Length; i++)
            {
                letters[i] = symbols[i]
                    .Where(symbol => System.Text.RegularExpressions.Regex.IsMatch(symbol.ToString(), @"\p{L}"))
                    .Distinct()
                    .ToArray();
                answer = Math.Max(answer, letters[i].Length);
            }

            // end
            
            return answer;
        }
    }
}