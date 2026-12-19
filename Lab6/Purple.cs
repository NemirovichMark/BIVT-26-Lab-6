using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)


        #endregion
        private static readonly char[] punc =
        {
            '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/'
        };
        //char op = { '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/' };
        private string Reverse(string text, int start, int end)
        {
            string srez = new string(text.Skip(start).Take(end - start + 1).Reverse().ToArray());
            return srez;
        }
        private string[] GetWords(string text)
        {
            return text.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(part => part.Trim(punc))
                                .Where(word => word.Length > 0 && word.Any(char.IsLetter) && !word.Any(char.IsDigit)).ToArray();

        }
        private int CountV(string word)
        {
            char[] vowels = "ёуеыаоэяиюeyuioa".ToCharArray();
            int count = word.Count(ch => vowels.Contains(char.ToLower(ch)));
            return count == 0 ? 1 : count;
        }
        private string[] SplitIntoLines(string input, int lineSize)
        {
            if (string.IsNullOrEmpty(input) || lineSize <= 0)
            {
                return Array.Empty<string>();
            }

            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] lines = new string[words.Length];
            int count = 0;

            var current = new System.Text.StringBuilder();

            foreach (string word in words)
            {
                if (current.Length == 0)
                {
                    current.Append(word);
                }
                else if (current.Length + word.Length + 1 <= lineSize)
                {
                    current.Append(' ').Append(word);
                }
                else
                {
                    lines[count] = current.ToString().Trim();
                    count++;
                    current.Clear();
                    current.Append(word);
                }
            }

            if (current.Length > 0)
            {
                lines[count] = current.ToString().Trim();
                count++;
            }

            Array.Resize(ref lines, count);
            return lines;
        }

        
        private char[] GetUnmatchedCodes(string text, int n)
        {
            if (n <= 0)
            {
                return Array.Empty<char>();
            }

            string safeText = text ?? string.Empty;

            return Enumerable.Range(32, 126 - 32 + 1)
                .Select(code => (char)code)
                .Where(ch => !safeText.Contains(ch))
                .Take(n)
                .ToArray();
        }

        private string[] ExtractLetterPairs(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length < 2)
            {
                return Array.Empty<string>();
            }

            string[] pairs = new string[text.Length - 1];
            int count = 0;

            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    pairs[count] = new string(new[] { text[i], text[i + 1] });
                    count++;
                }
            }

            Array.Resize(ref pairs, count);
            return pairs;
        }
        private string AddSpaces(string input, int LineSize)
        {
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length <= 1 || input.Length >= LineSize)
            {
                return input;
            }

            int gaps = words.Length - 1;
            int ExtraSp = LineSize - input.Length;
            int allin = ExtraSp / gaps;
            int perv = ExtraSp % gaps;

            var sp = new System.Text.StringBuilder();
            for (int i = 0; i < words.Length; i++)
            {
                sp.Append(words[i]);
                if (i < gaps)
                {
                    int spacecount = 1 + allin + (i < perv ? 1 : 0);
                    sp.Append(' ', spacecount);
                }
            }

            return sp.ToString();
        }
        public string Task1(string text)
        {
            string answer = null;

            // code here
            answer = string.Join(" ", text.Split(' ').Select(x =>
            {
                if (string.IsNullOrEmpty(x))
                    return x;
                int start = 0;
                int end = x.Length - 1;
                while (start <= end && punc.Contains(x[start]))
                { start++; }
                while (end >= start && punc.Contains(x[end]))
                {
                    end--;
                }
                if (start >= end)
                    return x;
                var slise = x.Skip(start).Take(end - start + 1);
                bool isword = slise.Any(char.IsLetter) && !slise.Any(char.IsDigit);
                if (!isword) return x;
                return x.Substring(0, start) + Reverse(x, start, end) + x.Substring(end + 1);
            }
            ));

            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            string[] input = SplitIntoLines(text, lineSize);
            for (int i = 0; i < input.Length - 1; i++)
            {
                input[i] = AddSpaces(input[i], lineSize);
            }
            answer = input;
            
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (text == null)
            {
                return answer;
            }

            table = Array.Empty<(string, char)>();

            if (text.Length < 2 || n <= 0)
            {
                answer = text;
                return answer;
            }

            char[] codes = GetUnmatchedCodes(text, n);
            string[] pairs = ExtractLetterPairs(text);

            if (codes.Length == 0 || pairs.Length == 0)
            {
                answer = text;
                return answer;
            }

            string[] topPairs = pairs
                .Select((pair, index) => (pair, index))
                .GroupBy(item => item.pair)
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.First().index)
                .Take(codes.Length)
                .Select(group => group.Key)
                .ToArray();

            int actualCount = topPairs.Length;
            table = new (string, char)[actualCount];

            var sb = new StringBuilder(text);

            for (int i = 0; i < actualCount; i++)
            {
                string pair = topPairs[i];
                char code = codes[i];
                table[i] = (pair, code);
                sb.Replace(pair, new string(code, 1));
            }

            answer = sb.ToString();
            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string[] words = GetWords(text);

            int[] syllableCounts = words.Select(w => CountV(w)).ToArray();
            int maxSyllables = syllableCounts.Max();

            int[,] matrix = new int[maxSyllables, 2];
            for (int s = 1; s <= maxSyllables; s++)
            {
                int row = s - 1;
                matrix[row, 0] = s;
                matrix[row, 1] = syllableCounts.Count(c => c == s);
            }

            answer = matrix;
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            texts = new string[symbols.Length];
            string[][] updatedWords = new string[symbols.Length][];

            for (int i = 0; i < symbols.Length; i++)
            {
                char[] currentChars = symbols[i] != null ? (char[])symbols[i].Clone() : Array.Empty<char>();
                StringBuilder sb = new StringBuilder(currentChars.Length);

                for (int j = 0; j < currentChars.Length; j++)
                {
                    char ch = currentChars[j];
                    sb.Append(ch);

                    if ((ch == '.' || ch == '!' || ch == '?') && j + 1 < currentChars.Length)
                    {
                        if (currentChars[j + 1] == ' ')
                        {
                            j++;
                        }
                        sb.AppendLine();
                    }
                }

                texts[i] = sb.ToString().Trim();

                string[] articleWords = (words != null && i < words.Length && words[i] != null)
                    ? words[i]
                        .Where(w => !string.IsNullOrWhiteSpace(w))
                        .Select(w => w.Trim().ToLowerInvariant())
                        .Distinct()
                        .ToArray()
                    : Array.Empty<string>();

                string[] extracted = GetWords(texts[i]);
                foreach (string rawWord in extracted)
                {
                    string normalized = rawWord.ToLowerInvariant();
                    if (Array.IndexOf(articleWords, normalized) < 0)
                    {
                        int oldLength = articleWords.Length;
                        Array.Resize(ref articleWords, oldLength + 1);
                        articleWords = articleWords.Take(oldLength).Append(normalized).ToArray();
                        answer++;
                    }
                }

                updatedWords[i] = articleWords;
            }

            words = updatedWords;
            // end


            return answer;
        }
    }
}
