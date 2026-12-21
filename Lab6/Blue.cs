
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
            List<string> words = new List<string>();

            if (text == null)
                return words.ToArray();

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
            List<string> numbers = new List<string>();

            if (text == null)
                return numbers.ToArray();

            int i = 0;

            while (i < text.Length)
            {
                bool hasSign = false;

                if ((text[i] == '-' || text[i] == '+') &&
                    i + 1 < text.Length &&
                    char.IsDigit(text[i + 1]))
                {
                    if (i == 0 ||
                        (!char.IsLetterOrDigit(text[i - 1]) &&
                         text[i - 1] != '_'))
                    {
                        hasSign = true;
                    }
                }

                if (char.IsDigit(text[i]) || hasSign)
                {
                    int start = i;

                    if (hasSign)
                        i++;

                    while (i < text.Length && char.IsDigit(text[i]))
                        i++;

                    if (i < text.Length &&
                        (text[i] == '.' || text[i] == ',') &&
                        i + 1 < text.Length &&
                        char.IsDigit(text[i + 1]))
                    {
                        i++;

                        while (i < text.Length && char.IsDigit(text[i]))
                            i++;
                    }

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

            long result = 0;

            while (index < text.Length &&
                   char.IsDigit(text[index]))
            {
                result = result * 10 + (text[index] - '0');

                if (result > (long)int.MaxValue + 1)
                    break;

                index++;
            }

            long value = result * sign;

            if (value > int.MaxValue)
                return int.MaxValue;

            if (value < int.MinValue)
                return int.MinValue;

            return (int)value;
        }

        private bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'';
        }

        private bool HasLetter(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsLetter(text[i]))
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
            return char.IsPunctuation(c) && !IsSentenceEnd(c);
        }

        private string NormalizeSpaces(string text)
        {
            StringBuilder result = new StringBuilder();
            bool previousSpace = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (char.IsWhiteSpace(c))
                {
                    if (!previousSpace && result.Length > 0)
                    {
                        result.Append(' ');
                        previousSpace = true;
                    }
                }
                else
                {
                    if (IsSentenceEnd(c) &&
                        result.Length > 0 &&
                        result[result.Length - 1] == ' ')
                    {
                        result.Length--;
                    }

                    result.Append(c);
                    previousSpace = false;
                }
            }

            return result.ToString().Trim();
        }

        private string RemoveDeletedWords(
            string text, string sequence)
        {
            bool[] remove = new bool[text.Length];

            int i = 0;

            while (i < text.Length)
            {
                if (IsWordChar(text[i]))
                {
                    int start = i;

                    while (i < text.Length && IsWordChar(text[i]))
                        i++;

                    int end = i;

                    string word = text.Substring(start, end - start);

                    if (word.Contains(sequence))
                    {
                        for (int j = start; j < end; j++)
                            remove[j] = true;

                        int left = start - 1;

                        while (left >= 0 &&
                               IsPunctuationChar(text[left]))
                        {
                            remove[left] = true;
                            left--;
                        }

                        int right = end;

                        while (right < text.Length &&
                               IsPunctuationChar(text[right]))
                        {
                            remove[right] = true;
                            right++;
                        }
                    }
                }
                else
                {
                    i++;
                }
            }

            StringBuilder result = new StringBuilder();

            for (int j = 0; j < text.Length; j++)
            {
                if (!remove[j])
                    result.Append(text[j]);
            }

            return NormalizeSpaces(result.ToString());
        }

        private string[] ExtractPlayerWords(char[] tiles)
        {
            List<string> words = new List<string>();
            StringBuilder current = new StringBuilder();

            if (tiles == null)
                return words.ToArray();

            for (int i = 0; i < tiles.Length; i++)
            {
                char c = tiles[i];

                if (char.IsLetter(c))
                {
                    current.Append(c);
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
                if (sequence.Length == 0)
                {
                    answer = NormalizeSpaces(text);
                }
                else
                {
                    answer = RemoveDeletedWords(text, sequence);
                }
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

                if (totalWords > 0)
                {
                    foreach (var item in counts)
                    {
                        list.Add((
                            item.Key,
                            (double)item.Value / totalWords
                        ));
                    }
                }

                list.Sort((a, b) =>
                {
                    int comparison = b.Share.CompareTo(a.Share);

                    if (comparison != 0)
                        return comparison;

                    return a.Letter.CompareTo(b.Letter);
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

                long sum = 0;

                for (int i = 0; i < numbers.Length; i++)
                {
                    sum += Parse(numbers[i]);
                }

                if (sum > int.MaxValue)
                    answer = int.MaxValue;
                else if (sum < int.MinValue)
                    answer = int.MinValue;
                else
                    answer = (int)sum;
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
                words = new string[symbols.Length];

                int[] scores = new int[symbols.Length];

                for (int i = 0; i < symbols.Length; i++)
                {
                    words[i] = ExtractPlayerWords(symbols[i]);

                    int score = 0;

                    for (int j = 0; j < words[i].Length; j++)
                    {
                        score += words[i][j].Length;
                    }

                    scores[i] = score;
                }

                if (scores.Length > 0)
                {
                    int[] sorted = (int[])scores.Clone();

                    Array.Sort(sorted);

                    double median;
                    int middle = sorted.Length / 2;

                    if (sorted.Length % 2 == 1)
                    {
                        median = sorted[middle];
                    }
                    else
                    {
                        median = (sorted[middle - 1] +
                                  sorted[middle]) / 2.0;
                    }

                    int winner = sorted[sorted.Length - 1];

                    answer = winner - median;
                }
            }

            // end

            return answer;
        }
    }
}
