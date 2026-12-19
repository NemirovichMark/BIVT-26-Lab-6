using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)

        //номер1 разворот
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

        //номер2 пробел
        public string AddSpaces(string input, int lineSize)
        {
            if (input == null || lineSize <= 0)
                return null;

            string[] words = Regex.Split(input, @"\p{Z}+")
                                  .Where(word => word.Length > 0)
                                  .ToArray();
            if (words.Length == 0)
                return null;

            int letters = words.Sum(word => word.Length);
            int gaps = words.Length - 1;
            if (letters + gaps > lineSize)
                return null;
            if (gaps == 0)
                return words[0];

            int spaces = (lineSize - letters) / gaps;
            int extra = (lineSize - letters) % gaps;
            StringBuilder result = new StringBuilder(words[0]);

            for (int i = 1; i < words.Length; i++)
            {
                result.Append(' ', spaces + (i <= extra ? 1 : 0));
                result.Append(words[i]);
            }
            return result.ToString();
        }

        //номер 3 
        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (text == null || n < 0 || n > 95)
                return null;

            char[] codes = new char[n];
            int count = 0;

            for (int i = 32; i <= 126 && count < n; i++)
            {
                if (text.IndexOf((char)i) < 0)
                {
                    codes[count] = (char)i;
                    count++;
                }
            }

            return count == n ? codes : null;
        }

        //номер 4 и 5 выделить слова
        public string[] GetWords(string text)
        {
            if (text == null)
                return null;

            return Regex.Matches(text,
                @"(?<![\p{L}\p{N}'-])[-']*\p{L}[\p{L}'-]*(?![\p{L}\p{N}'-])")
                .Cast<Match>()
                .Select(match => match.Value)
                .ToArray();
        }


        //номер 3 пары букв
        private string[] GetPairs(string text)
        {
            if (text.Length < 2)
                return new string[0];

            string[] pairs = new string[text.Length - 1];
            int count = 0;

            for (int i = 0; i < text.Length - 1; i++)
            {
                string pair = text.Substring(i, 2);
                if (Regex.IsMatch(pair, @"^\p{L}{2}$"))
                {
                    pairs[count] = pair;
                    count++;
                }
            }

            Array.Resize(ref pairs, count);
            return pairs;
        }

        //номер 5
        private string RestoreText(char[] symbols)
        {
            string raw = new string(symbols).Trim();

            return Regex.Replace(raw,
                @"((?:[!?]|(?<!\d)\.|\.(?!\d))+)(?![.!?])[\p{Z}\t\r\n]*(?=\S)",
                "$1\r\n");
        }


        // номер4 слоги
        private int CountSyllables(string word)
        {
            const string vowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";
            int count = 0;

            foreach (char c in word)
            {
                if (vowels.IndexOf(c) >= 0)
                    count++;
            }

            return Math.Max(1, count);
        }
        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            if (text == null)
                return answer;

            answer = text;


            foreach (Match word in Regex.Matches(text,
     @"(?<![\p{L}\p{N}'-])[-']*\p{L}[\p{L}'-]*(?![\p{L}\p{N}'-])"))
            {
                answer = Reverse(answer, word.Index, word.Index + word.Length - 1);
            }
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            if (text == null || lineSize <= 0)
                return answer;

            string[] words = Regex.Split(text, @"\p{Z}+")
                                  .Where(word => word.Length > 0)
                                  .ToArray();

            if (words.Length == 0 || words.Any(word => word.Length > lineSize))
                return answer;

            string[] lines = new string[words.Length];
            int count = 0;
            string line = words[0];

            for (int i = 1; i < words.Length; i++)
            {
                if (line.Length + 1 + words[i].Length <= lineSize)
                {
                    line += " " + words[i];
                }
                else
                {
                    lines[count++] = AddSpaces(line, lineSize);
                    line = words[i];
                }
            }

            lines[count++] = line;
            Array.Resize(ref lines, count);
            answer = lines;

            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (text == null || n < 0)
                return answer;

            char[] codes = GetUnmatchedCodes(text, n);
            if (codes == null)
                return answer;


            string[] pairs = GetPairs(text)
                .GroupBy(pair => pair)
                .OrderByDescending(group => group.Count())
                .Take(n)
                .Select(group => group.Key)
                .ToArray();

            if (pairs.Length < n)
                return answer;

            table = new (string, char)[n];
            answer = text;

            for (int i = 0; i < n; i++)
            {
                table[i] = (pairs[i], codes[i]);
                answer = answer.Replace(pairs[i], new string(codes[i], 1));
            }

            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            if (text == null)
                return answer;

            string[] words = GetWords(text);
            if (words.Length == 0)
                return answer;

            int[] counts = new int[text.Length + 1];
            int maxSyllables = 0;

            foreach (string word in words)
            {
                int syllables = CountSyllables(word);
                counts[syllables]++;
                maxSyllables = Math.Max(maxSyllables, syllables);
            }

            answer = new int[maxSyllables, 2];

            for (int i = 0; i < maxSyllables; i++)
            {
                answer[i, 0] = i + 1;
                answer[i, 1] = counts[i + 1];
            }

            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            if (symbols == null || words == null || symbols.Length != words.Length
                || symbols.Any(row => row == null))
                return answer;

            texts = new string[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                texts[i] = RestoreText(symbols[i]);

                string[] oldWords = (words[i] ?? new string[0])
                    .Select(word => word.ToLowerInvariant())
                    .Distinct()
                    .ToArray();

                string[] articleWords = GetWords(texts[i])
                    .Select(word => word.ToLowerInvariant())
                    .Distinct()
                    .ToArray();

                string[] newWords = articleWords.Except(oldWords).ToArray();
                answer += newWords.Length;
                words[i] = oldWords.Concat(newWords).ToArray();
            }


            // end

            return answer;
        }
    }
}