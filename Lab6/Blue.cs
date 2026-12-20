using System;
using System.Text;

namespace Lab6
{
    public class Blue
    {
        #region place for your methods (3+)

        private static bool IsLetter(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')
                || (c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я')
                || c == 'Ё' || c == 'ё';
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

        private static bool IsSeparator(char c)
        {
            return c == ' ' || c == '\t' || c == '\n' || c == '\r'
                || char.IsSeparator(c);
        }

        private static bool IsVowel(char c)
        {
            char lower = char.ToLowerInvariant(c);
            return "аеёиоуыэюяaeiouy".IndexOf(lower) >= 0;
        }

        private static string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new string[0];

            string[] temp = new string[text.Length];
            int count = 0;
            var current = new StringBuilder();
            bool precededByDigit = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (char.IsLetter(c) || c == '-' || c == '\'')
                {
                    if (current.Length == 0 && i > 0 && char.IsDigit(text[i - 1]))
                        precededByDigit = true;
                    current.Append(c);
                }
                else
                {
                    if (current.Length > 0)
                    {
                        if (!precededByDigit)
                            temp[count++] = current.ToString();
                        current.Clear();
                        precededByDigit = false;
                    }
                }
            }

            if (current.Length > 0 && !precededByDigit)
                temp[count++] = current.ToString();

            string[] result = new string[count];
            Array.Copy(temp, result, count);
            return result;
        }

        private static string[] GetNumbers(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new string[0];

            string[] temp = new string[text.Length];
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
                        temp[count++] = text.Substring(start, i - start);
                }
                else
                {
                    i++;
                }
            }

            string[] result = new string[count];
            Array.Copy(temp, result, count);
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

        private static string[] GetSentences(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new string[0];

            string[] temp = new string[text.Length];
            int count = 0;
            var current = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                current.Append(c);

                if (IsSentenceEnd(c))
                {
                    string s = current.ToString().Trim();
                    if (s.Length > 0)
                        temp[count++] = s;
                    current.Clear();
                }
            }

            string rest = current.ToString().Trim();
            if (rest.Length > 0)
                temp[count++] = rest;

            string[] result = new string[count];
            Array.Copy(temp, result, count);
            return result;
        }

         private static string[] WrapLines(string text, int lineSize)
        {
            if (string.IsNullOrEmpty(text) || lineSize <= 0)
                return null;

            string[] words = text.Split(new[] { ' ', '\t', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 0)
                return new string[0];

            string[] temp = new string[words.Length];
            int count = 0;
            var current = new StringBuilder();

            foreach (string word in words)
            {
                if (word.Length > lineSize)
                    return null;

                if (current.Length == 0)
                {
                    current.Append(word);
                }
                else if (current.Length + 1 + word.Length <= lineSize)
                {
                    current.Append(' ');
                    current.Append(word);
                }
                else
                {
                    temp[count++] = current.ToString();
                    current.Clear();
                    current.Append(word);
                }
            }

            if (current.Length > 0)
                temp[count++] = current.ToString();

            string[] result = new string[count];
            Array.Copy(temp, result, count);
            return result;
        }

        private static int CompareStrings(string str1, string str2)
        {
            if (str1 == null && str2 == null) return 0;
            if (str1 == null) return -1;
            if (str2 == null) return 1;

            int len = Math.Min(str1.Length, str2.Length);
            for (int i = 0; i < len; i++)
            {
                char c1 = char.ToLowerInvariant(str1[i]);
                char c2 = char.ToLowerInvariant(str2[i]);
                if (c1 < c2) return -1;
                if (c1 > c2) return 1;
            }

            if (str1.Length < str2.Length) return -1;
            if (str1.Length > str2.Length) return 1;
            return 0;
        }

        #endregion

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            if (string.IsNullOrEmpty(text) || lineSize <= 0)
                return null;

            answer = WrapLines(text, lineSize);

            return answer;
        }

         public string Task2(string text, string sequence)
        {
            string answer = null;

            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(sequence))
                return null;

            var result = new StringBuilder();
            int i = 0;
            int n = text.Length;

            bool IsTightPunctuation(char c)
            {
                return c == ',' || c == '.' || c == '!' || c == '?' || c == ';' || c == ':';
            }

            while (i < n)
            {
                char c = text[i];

                if (IsLetter(c) || c == '-' || c == '\'')
                {
                    int start = i;
                    while (i < n && (IsLetter(text[i]) || text[i] == '-' || text[i] == '\''))
                        i++;
                    string word = text.Substring(start, i - start);

                    bool contains = word.IndexOf(sequence, StringComparison.Ordinal) >= 0;

                    if (contains)
                    {
                        if (result.Length > 0 && result[result.Length - 1] == '"')
                            result.Length--;

                        while (i < n && IsPunctuation(text[i]) && !IsSentenceEnd(text[i]))
                            i++;
                    }
                    else
                    {
                        result.Append(word);
                        while (i < n && IsPunctuation(text[i]) && !IsSentenceEnd(text[i]))
                        {
                            if (IsTightPunctuation(text[i]))
                            {
                                if (result.Length > 0 && result[result.Length - 1] == ' ')
                                    result.Length--;
                            }
                            result.Append(text[i]);
                            i++;
                        }
                    }
                }
                else if (IsSentenceEnd(c))
                {
                    result.Append(c);
                    i++;
                }
                else if (IsPunctuation(c))
                {
                    result.Append(c);
                    i++;
                }
                else if (IsSeparator(c))
                {
                    if (result.Length > 0 && result[result.Length - 1] != ' ')
                        result.Append(' ');
                    i++;
                }
                else
                {
                    result.Append(c);
                    i++;
                }
            }

            string res = result.ToString().Trim();
            answer = res;
            return answer;
        }

        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;

            if (string.IsNullOrEmpty(text))
                return null;

            string[] words = GetWords(text);
            if (words.Length == 0)
                return null;

            char[] letters = new char[words.Length];
            int[] counts = new int[words.Length];
            int uniqueCount = 0;
            int total = 0;

            for (int w = 0; w < words.Length; w++)
            {
                string word = words[w];
                if (string.IsNullOrEmpty(word)) continue;

                char first = char.ToLowerInvariant(word[0]);
                if (!char.IsLetter(first)) continue;

                total++;

                int found = -1;
                for (int k = 0; k < uniqueCount; k++)
                {
                    if (letters[k] == first)
                    {
                        found = k;
                        break;
                    }
                }

                if (found >= 0)
                {
                    counts[found]++;
                }
                else
                {
                    letters[uniqueCount] = first;
                    counts[uniqueCount] = 1;
                    uniqueCount++;
                }
            }

            if (total == 0)
                return null;

            var list = new (char, double)[uniqueCount];
            for (int k = 0; k < uniqueCount; k++)
            {
                double share = (double)counts[k] / total;
                list[k] = (letters[k], share);
            }

            for (int a = 0; a < uniqueCount - 1; a++)
            {
                for (int b = 0; b < uniqueCount - 1 - a; b++)
                {
                    bool swap = false;
                    if (list[b].Item2 < list[b + 1].Item2)
                        swap = true;
                    else if (list[b].Item2 == list[b + 1].Item2 && list[b].Item1 > list[b + 1].Item1)
                        swap = true;

                    if (swap)
                    {
                        var tmp = list[b];
                        list[b] = list[b + 1];
                        list[b + 1] = tmp;
                    }
                }
            }

            answer = list;
            return answer;
        }

        public int Task4(string text)
        {
            int answer = 0;

            if (string.IsNullOrEmpty(text))
                return 0;

            string[] numbers = GetNumbers(text);
            if (numbers.Length == 0)
                return 0;

            long sum = 0;
            foreach (string num in numbers)
                sum += Parse(num);

            if (sum > int.MaxValue) answer = int.MaxValue;
            else if (sum < int.MinValue) answer = int.MinValue;
            else answer = (int)sum;

            return answer;
        }

        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            if (symbols == null || symbols.Length == 0)
                return 0;

            words = new string[symbols.Length][];

            for (int p = 0; p < symbols.Length; p++)
            {
                char[] pile = symbols[p];
                if (pile == null)
                {
                    words[p] = new string[0];
                    continue;
                }

                string[] temp = new string[pile.Length];
                int count = 0;
                var currentWord = new StringBuilder();

                for (int i = 0; i < pile.Length; i++)
                {
                    char c = pile[i];

                    if (char.IsLetter(c))
                    {
                        currentWord.Append(c);
                    }
                    else
                    {
                        if (currentWord.Length > 0)
                        {
                            temp[count++] = currentWord.ToString();
                            currentWord.Clear();
                        }
                    }
                }

                if (currentWord.Length > 0)
                    temp[count++] = currentWord.ToString();

                string[] playerWords = new string[count];
                Array.Copy(temp, playerWords, count);
                words[p] = playerWords;
            }

            int playerCount = symbols.Length;
            double[] results = new double[playerCount];
            for (int p = 0; p < playerCount; p++)
                results[p] = words[p].Length;

            double maxResult = results[0];
            for (int p = 1; p < playerCount; p++)
                if (results[p] > maxResult)
                    maxResult = results[p];

            double[] sorted = new double[playerCount];
            Array.Copy(results, sorted, playerCount);
            Array.Sort(sorted);

            double median;
            int mid = playerCount / 2;
            if (playerCount % 2 == 1)
                median = sorted[mid];
            else
                median = (sorted[mid - 1] + sorted[mid]) / 2.0;

            answer = maxResult - median;
            return answer;
        }
    }
}
