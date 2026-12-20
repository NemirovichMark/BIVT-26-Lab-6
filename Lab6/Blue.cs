using System;
using System.Text;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)

        private bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'';
        }

        private static bool IsPunctuation(char c)
        {
            return c == '.' || c == '!' || c == '?' || c == ','
                   || c == ':' || c == '"' || c == ';' || c == '–'
                   || c == '(' || c == ')' || c == '[' || c == ']'
                   || c == '{' || c == '}' || c == '/';
        }

        private static bool IsSentenceEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }

        private static string[] GetWords(string text)
        {
            var words = new string[text.Length];
            var current = new StringBuilder();
            bool pbd = false;
            int count = 0;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (char.IsLetter(c) || c == '-' || c == '\'')
                {
                    if (current.Length == 0 && i > 0 && char.IsDigit(text[i - 1]))
                    {
                        pbd = true;
                    }
                    current.Append(c);
                }
                else
                {
                    if (current.Length > 0)
                    {
                        if (!pbd)
                            words[count++] = current.ToString();
                        current.Clear();
                        pbd = false;
                    }
                }
            }

            if (current.Length > 0 && !pbd)
                words[count++] = current.ToString();

            var result = new string[count];
            Array.Copy(words, result, count);
            return result;
        }

        private bool IsDigit(char c)
        {
            return c >= '0' && c <= '9';
        }

        private static string[] GetNumbers(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new string[0];

            var numbers = new string[text.Length];
            int count = 0;
            int i = 0;
            int n = text.Length;

            while (i < n)
            {
                char c = text[i];

                bool startsNumber = false;
                if (char.IsDigit(c))
                    startsNumber = true;
                else if (c == '-' && i + 1 < n && char.IsDigit(text[i + 1]))
                    startsNumber = true;

                if (startsNumber)
                {
                    int start = i;
                    if (c == '-')
                        i++;

                    while (i < n && char.IsDigit(text[i]))
                        i++;

                    if (i < n && (text[i] == '.' || text[i] == ',')
                              && i + 1 < n && char.IsDigit(text[i + 1]))
                    {
                        i++;
                        while (i < n && char.IsDigit(text[i]))
                            i++;
                    }

                    bool followedByLetter = (i < n && char.IsLetter(text[i]));

                    if (!followedByLetter)
                    {
                        numbers[count++] = text.Substring(start, i - start);
                    }
                }
                else
                {
                    i++;
                }
            }

            var result = new string[count];
            Array.Copy(numbers, result, count);
            return result;
        }

        private static int Parse(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            int i = 0;
            bool negative = false;

            if (text[0] == '-')
            {
                negative = true;
                i = 1;
            }
            else if (text[0] == '+')
            {
                i = 1;
            }

            long value = 0;
            while (i < text.Length && char.IsDigit(text[i]))
            {
                value = value * 10 + (text[i] - '0');
                i++;
            }

            if (negative)
                value = -value;

            if (value > int.MaxValue) return int.MaxValue;
            if (value < int.MinValue) return int.MinValue;

            return (int)value;
        }

        private string[] BuildWords(char[] symbols)
        {
            if (symbols == null || symbols.Length == 0)
                return new string[0];

            string[] temp = new string[symbols.Length + 1];
            int count = 0;
            string current = "";

            foreach (char c in symbols)
            {
                if (char.IsLetter(c))
                {
                    current += c;
                }
                else
                {
                    if (current.Length > 0)
                    {
                        temp[count++] = current;
                        current = "";
                    }
                }
            }

            if (current.Length > 0)
                temp[count++] = current;

            string[] result = new string[count];
            for (int i = 0; i < count; i++)
                result[i] = temp[i];

            return result;
        }

        private double Median(int[] values)
        {
            if (values.Length == 0)
                return 0;

            int[] sorted = (int[])values.Clone();
            Array.Sort(sorted);

            int n = sorted.Length;
            if (n % 2 == 1)
                return sorted[n / 2];
            else
                return (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
        }

        private int Max(int[] values)
        {
            int max = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] > max)
                    max = values[i];
            }
            return max;
        }

        #endregion

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;
            // code here
            var lines = new string[text.Length];
            int lineCount = 0;
            string n = "";
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string w in words)
            {
                if (n == "")
                {
                    n = w;
                }
                else if (n.Length + 1 + w.Length <= lineSize)
                {
                    n += " " + w;
                }
                else
                {
                    lines[lineCount++] = n;
                    n = w;
                }
            }
            if (n != "")
            {
                lines[lineCount++] = n;
            }
            answer = new string[lineCount];
            Array.Copy(lines, answer, lineCount);
            // end
            return answer;
        }

        public string Task2(string text, string sequence)
        {
            string answer = null;
            // code here
            var words = new (int start, int end)[text.Length];
            int wordCount = 0;
            int i = 0;
            while (i < text.Length)
            {
                if (IsWordChar(text[i]))
                {
                    int start = i;
                    while (i < text.Length && IsWordChar(text[i]))
                    {
                        i++;
                    }
                    words[wordCount++] = (start, i);
                }
                else
                {
                    i++;
                }
            }
            bool[] n = new bool[text.Length];
            for (int j = 0; j < text.Length; j++)
            {
                n[j] = true;
            }
            for (int w = 0; w < wordCount; w++)
            {
                string wordText = text.Substring(words[w].start, words[w].end - words[w].start);
                if (wordText.Contains(sequence))
                {
                    for (int j = words[w].start; j < words[w].end; j++)
                    {
                        n[j] = false;
                    }
                    int ind = words[w].start - 1;
                    while (ind >= 0 && IsPunctuation(text[ind]) && !IsSentenceEnd(text[ind]))
                    {
                        n[ind] = false;
                        ind--;
                    }
                    ind = words[w].end;
                    while (ind < text.Length && IsPunctuation(text[ind]) && !IsSentenceEnd(text[ind]))
                    {
                        n[ind] = false;
                        ind++;
                    }
                }
            }
            var res = new StringBuilder();
            for (int j = 0; j < text.Length; j++)
            {
                if (n[j])
                {
                    res.Append(text[j]);
                }
            }
            string result = res.ToString();
            var clres = new StringBuilder();
            foreach (char c in result)
            {
                if (c == ' ' || c == '\t' || c == '\n' || c == '\r')
                {
                    if (clres.Length > 0 && clres[clres.Length - 1] != ' ')
                    { clres.Append(' '); }
                }
                else
                {
                    clres.Append(c);
                }
            }
            answer = clres.ToString().Trim();
            // end
            return answer;
        }

        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;
            // code here
            string[] words = GetWords(text);
            if (words.Length == 0)
                return Array.Empty<(char, double)>();
            char[] letters = words
                .Where(w => w.Length > 0 && char.IsLetter(w[0]))
                .Select(w => char.ToLower(w[0]))
                .ToArray();
            if (letters.Length == 0)
                return Array.Empty<(char, double)>();
            double total = letters.Length;
            answer = letters
                .GroupBy(c => c)
                .Select(g => (g.Key, g.Count() / total))
                .OrderByDescending(x => x.Item2)
                .ThenBy(x => x.Item1)
                .ToArray();
            // end
            return answer;
        }

        public int Task4(string text)
        {
            int answer = 0;
            // code here
            string[] numbers = GetNumbers(text);
            if (numbers.Length == 0)
                return 0;

            long sum = 0;
            foreach (string num in numbers)
            {
                sum += Parse(num);
            }
            if (sum > int.MaxValue) answer = int.MaxValue;
            else if (sum < int.MinValue) answer = int.MinValue;
            else answer = (int)sum;
            // end
            return answer;
        }

        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;
            // code here
            if (symbols == null || symbols.Length == 0)
            {
                words = new string[0][];
                return 0;
            }

            words = new string[symbols.Length][];
            int[] results = new int[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                words[i] = BuildWords(symbols[i]); 
                results[i] = words[i].Length;
            }

            answer = Max(results) - Median(results);
            // end
            return answer;
        }
    }
}
