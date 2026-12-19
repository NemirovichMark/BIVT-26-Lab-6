
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab6
{
    public class Blue
    {
        #region place for your methods (3+)

        public string[] GetWords(string text)
        {
            if (text == null)
                return null;

            List<string> words = new List<string>();
            int i = 0;

            while (i < text.Length)
            {
                if (IsWordChar(text[i]))
                {
                    int start = i;

                    while (i < text.Length && IsWordChar(text[i]))
                        i++;

                    string word = text.Substring(start, i - start)
                        .Trim('-', '\'');

                    if (word.Length > 0 && HasLetter(word))
                        words.Add(word);
                }
                else
                {
                    i++;
                }
            }

            return words.ToArray();
        }

        public string[] GetNumbers(string text)
        {
            if (text == null)
                return null;

            List<string> numbers = new List<string>();
            int i = 0;

            while (i < text.Length)
            {
                if (char.IsDigit(text[i]))
                {
                    int start = i;

                    if (start > 0 && text[start - 1] == '-')
                    {
                        bool validSign =
                            start - 1 == 0 ||
                            (!IsWordChar(text[start - 2]) &&
                             !char.IsDigit(text[start - 2]));

                        if (validSign)
                            start--;
                    }

                    while (i < text.Length && char.IsDigit(text[i]))
                        i++;

                    bool isDecimal = false;

                    if (i < text.Length &&
                        (text[i] == '.' || text[i] == ','))
                    {
                        if (i + 1 < text.Length &&
                            char.IsDigit(text[i + 1]))
                        {
                            isDecimal = true;
                            i++;

                            while (i < text.Length &&
                                   char.IsDigit(text[i]))
                                i++;
                        }
                    }

                    // Only decimal numbers are counted.
                    if (isDecimal)
                        numbers.Add(text.Substring(start, i - start));
                }
                else
                {
                    i++;
                }
            }

            return numbers.ToArray();
        }

        public int Parse(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            int index = 0;
            int sign = 1;

            if (text[0] == '-')
            {
                sign = -1;
                index = 1;
            }
            else if (text[0] == '+')
            {
                index = 1;
            }

            int result = 0;

            while (index < text.Length &&
                   char.IsDigit(text[index]))
            {
                result = result * 10 + (text[index] - '0');
                index++;
            }

            return result * sign;
        }

        private bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'';
        }

        private bool HasLetter(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                if (char.IsLetter(s[i]))
                    return true;
            }

            return false;
        }

        private bool IsSentenceEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }

        private bool IsPunctuationChar(char c)
        {
            const string punct = ".,!?;:\"'-()[]{} /";

            return punct.IndexOf(c) >= 0 && c != ' ';
        }

        private string CleanDeletedWordNeighbors(
            string s, int start, int end)
        {
            int left = start;

            while (left > 0 &&
                   (char.IsWhiteSpace(s[left - 1]) ||
                   (IsPunctuationChar(s[left - 1]) &&
                    !IsSentenceEnd(s[left - 1]))))
            {
                left--;
            }

            int right = end;

            while (right < s.Length &&
                   IsPunctuationChar(s[right]) &&
                   !IsSentenceEnd(s[right]))
            {
                right++;
            }

            string before = s.Substring(0, left);
            string after = s.Substring(right);

            return before + after;
        }

        private string NormalizeSpaces(string text)
        {
            StringBuilder result = new StringBuilder();
            bool previousSpace = false;

            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsWhiteSpace(text[i]))
                {
                    if (!previousSpace && result.Length > 0)
                    {
                        result.Append(' ');
                        previousSpace = true;
                    }
                }
                else
                {
                    result.Append(text[i]);
                    previousSpace = false;
                }
            }

            return result.ToString().Trim();
        }

        private string[] ExtractPlayerWords(char[] tiles)
        {
            List<string> words = new List<string>();
            StringBuilder current = new StringBuilder();

            for (int i = 0; i < tiles.Length; i++)
            {
                char c = tiles[i];

                if (char.IsLetter(c))
                {
                    current.Append(char.ToLowerInvariant(c));
                }
                else
                {
                    if (current.Length > 0)
                    {
                        words.Add(current.ToString());
                        current.Clear();
                    }
                }
            }

            if (current.Length > 0)
                words.Add(current.ToString());

            return words.ToArray();
        }

        #endregion

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            // code here

            if (text != null && lineSize > 0)
            {
                string[] words = text.Split(
                    (char[])null,
                    StringSplitOptions.RemoveEmptyEntries);

                List<string> lines = new List<string>();
                StringBuilder current = new StringBuilder();

                bool valid = true;

                for (int i = 0; i < words.Length; i++)
                {
                    string word = words[i];

                    if (word.Length > lineSize)
                    {
                        valid = false;
                        break;
                    }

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
                        lines.Add(current.ToString());
                        current.Clear();
                        current.Append(word);
                    }
                }

                if (valid)
                {
                    if (current.Length > 0)
                        lines.Add(current.ToString());

                    answer = lines.ToArray();
                }
            }

            // end

            return answer;
        }

        public string Task2(string text, string sequence)
        {
            string answer = null;

            // code here

            if (text != null && sequence != null)
            {
                string current = text;

                if (sequence.Length > 0)
                {
                    int i = 0;

                    while (i < current.Length)
                    {
                        if (IsWordChar(current[i]))
                        {
                            int start = i;

                            while (i < current.Length &&
                                   IsWordChar(current[i]))
                            {
                                i++;
                            }

                            string word = current.Substring(
                                start, i - start);

                            if (word.Contains(sequence))
                            {
                                current = CleanDeletedWordNeighbors(
                                    current, start, i);

                                i = Math.Max(0, start - 1);
                            }
                        }
                        else
                        {
                            i++;
                        }
                    }
                }

                answer = NormalizeSpaces(current);
            }

            // end

            return answer;
        }

        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;

            // code here

            if (text != null)
            {
                string[] words = GetWords(text);

                Dictionary<char, int> counts =
                    new Dictionary<char, int>();

                int totalWords = 0;

                for (int i = 0; i < words.Length; i++)
                {
                    char first = ' ';

                    for (int j = 0; j < words[i].Length; j++)
                    {
                        if (char.IsLetter(words[i][j]))
                        {
                            first = char.ToLowerInvariant(words[i][j]);
                            break;
                        }
                    }

                    if (first != ' ')
                    {
                        totalWords++;

                        if (counts.ContainsKey(first))
                            counts[first]++;
                        else
                            counts[first] = 1;
                    }
                }

                List<(char Letter, double Share)> list =
                    new List<(char, double)>();

                foreach (var kv in counts)
                {
                    list.Add((
                        kv.Key,
                        (double)kv.Value / totalWords
                    ));
                }

                list.Sort((a, b) =>
                {
                    int cmp = b.Share.CompareTo(a.Share);

                    return cmp != 0
                        ? cmp
                        : a.Letter.CompareTo(b.Letter);
                });

                answer = list.ToArray();
            }

            // end

            return answer;
        }

        public int Task4(string text)
        {
            int answer = 0;

            // code here

            if (text != null)
            {
                string[] numbers = GetNumbers(text);
                int sum = 0;

                for (int i = 0; i < numbers.Length; i++)
                {
                    sum += Parse(numbers[i]);
                }

                answer = sum;
            }

            // end

            return answer;
        }

        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here

            if (symbols != null)
            {
                string[][] playerWords =
                    new string[symbols.Length][];

                int[] scores = new int[symbols.Length];

                for (int i = 0; i < symbols.Length; i++)
                {
                    if (symbols[i] == null)
                        symbols[i] = new char[0];

                    playerWords[i] = ExtractPlayerWords(symbols[i]);

                    int totalLetters = 0;

                    for (int j = 0; j < playerWords[i].Length; j++)
                    {
                        totalLetters += playerWords[i][j].Length;
                    }

                    scores[i] = totalLetters;
                }

                words = playerWords;

                if (scores.Length > 0)
                {
                    int[] sorted = (int[])scores.Clone();

                    Array.Sort(sorted);

                    int winner = sorted[sorted.Length - 1];

                    double median;
                    int mid = sorted.Length / 2;

                    if (sorted.Length % 2 == 1)
                    {
                        median = sorted[mid];
                    }
                    else
                    {
                        median = (sorted[mid - 1] + sorted[mid]) / 2.0;
                    }

                    answer = winner - median;
                }
            }

            // end

            return answer;
        }
    }
}
