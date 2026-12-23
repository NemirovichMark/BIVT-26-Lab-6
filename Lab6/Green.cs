using System;

namespace Lab6
{
    public class Green
    {
        #region  place for your methods (2+)
        private const string Alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

        public string[] GetWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;

            return System.Text.RegularExpressions.Regex.Matches(text, @"\b\p{L}+(['-]\p{L}+)*\b")
                .Select(m => m.Value).ToArray();
        }

        private int LetterOrder(char c)
        {
            if (c == 'ё') return 'е' * 2 + 1;
            return c * 2;
        }

        public int CompareStrings(string str1, string str2)
        {
            if (str1 == null || str2 == null) return 0;

            string a = str1.ToLowerInvariant();
            string b = str2.ToLowerInvariant();
            for (int i = 0; i < a.Length && i < b.Length; i++)
            {
                int x = LetterOrder(a[i]);
                int y = LetterOrder(b[i]);
                if (x != y) return x < y ? -1 : 1;
            }
            if (a.Length == b.Length) return 0;
            return a.Length < b.Length ? -1 : 1;
        }
        #endregion
        
        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer = null;
            
            // code here
            if (string.IsNullOrWhiteSpace(text)) return null;

            string lower = text.ToLowerInvariant();
            int total = lower.Count(char.IsLetter);
            if (total == 0) return null;

            answer = Alphabet.Select(c => (c, count: lower.Count(ch => ch == c)))
                .Where(pair => pair.count > 0)
                .Select(pair => (pair.c, (double)pair.count / total)).ToArray();
            // end

            return answer;
        }
        public char[] Task2(string text)
        {
            char[] answer = null;
            
            // code here
            string[] words = GetWords(text);
            if (words == null || words.Length == 0) return null;

            answer = words.GroupBy(word => char.ToLowerInvariant(word[0]))
                .OrderByDescending(group => group.Count())
                .ThenBy(group => LetterOrder(group.Key))
                .Select(group => group.Key).ToArray();
            // end

            return answer;
        }
        public string[] Task3(string text, string sequence)
        {
            string[] answer = null;
            
            // code here
            string[] words = GetWords(text);
            if (words == null || words.Length == 0 || string.IsNullOrWhiteSpace(sequence))
                return null;

            answer = words.Where(word => word.Contains(sequence)).Distinct().ToArray();
            // end

            return answer;
        }
        public string[] Task4(string surnames)
        {
            string[] answer = null;
            
            // code here
            if (string.IsNullOrWhiteSpace(surnames)) return null;
            answer = surnames.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (answer.Length == 0) return null;

            for (int i = 1; i < answer.Length; i++)
            {
                string current = answer[i];
                int j = i;
                while (j > 0 && CompareStrings(answer[j - 1], current) > 0)
                {
                    answer[j] = answer[j - 1];
                    j--;
                }
                answer[j] = current;
            }
            // end

            return answer;
        }
        public (int, double) Task5(char[][] symbols, out string[][] sentences)
        {
            (int, double) answer = (0, 0d);
            sentences = null;

            // code here
            if (symbols == null || symbols.Length == 0 || symbols.Any(row => row == null))
                return answer;

            sentences = new string[symbols.Length][];
            int maximum = 0;
            int total = 0;
            for (int i = 0; i < symbols.Length; i++)
            {
                string message = new string(symbols[i]);
                sentences[i] = System.Text.RegularExpressions.Regex.Matches(message, @"[^.!?\s](?:[^.!?]|(?<=\d)\.(?=\d))*(?:(?!(?<=\d)\.(?=\d))[.!?])+")
                    .Select(m => m.Value.Trim()).ToArray();
                int count = sentences[i].Length;
                maximum = Math.Max(maximum, count);
                total += count;
            }
            answer = (maximum, (double)total / symbols.Length);
            // end
            
            return answer;
        }
    }
}
