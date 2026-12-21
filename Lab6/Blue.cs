using System;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)

        private string[] GetWords(string text)
        {
            string[] words = new string[0];
            int i = 0;
            while (i < text.Length)
            {
                if (char.IsLetterOrDigit(text[i]) || text[i] == '-' || text[i] == '\'')
                {
                    int start = i;
                    bool hasDigit = false;
                    while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '-' || text[i] == '\''))
                    {
                        if (char.IsDigit(text[i]))
                        {
                            hasDigit = true;
                        }
                        i++;
                    }

                    if (!hasDigit)
                    {
                        string token = text.Substring(start, i - start).TrimStart('-', '\'');
                        if (token.Length > 0)
                        {
                            Array.Resize(ref words, words.Length + 1);
                            words[words.Length - 1] = token;
                        }
                    }
                }
                else
                {
                    i++;
                }
            }
            return words;
        }

        private string[] GetNumbers(string text)
        {
            string[] numbers = new string[0];
            int i = 0;
            while (i < text.Length)
            {
                if (char.IsDigit(text[i]))
                {
                    int start = i;
                    while (i < text.Length && char.IsDigit(text[i]))
                    {
                        i++;
                    }
                    string number = text.Substring(start, i - start);

                    if (i + 1 < text.Length && (text[i] == '.' || text[i] == ',') && char.IsDigit(text[i + 1]))
                    {
                        i++;
                        while (i < text.Length && char.IsDigit(text[i]))
                        {
                            i++;
                        }
                    }

                    bool ok = true;
                    if (start > 0 && char.IsLetter(text[start - 1]))
                    {
                        ok = false;
                    }
                    if (i < text.Length && char.IsLetter(text[i]))
                    {
                        ok = false;
                    }

                    if (ok)
                    {
                        if (start > 0 && text[start - 1] == '-')
                        {
                            if (start == 1 || !char.IsLetterOrDigit(text[start - 2]))
                            {
                                number = "-" + number;
                            }
                        }

                        Array.Resize(ref numbers, numbers.Length + 1);
                        numbers[numbers.Length - 1] = number;
                    }
                }
                else
                {
                    i++;
                }
            }
            return numbers;
        }

        private int Parse(string text)
        {
            int sign = 1;
            int start = 0;
            if (text.Length > 0 && text[0] == '-')
            {
                sign = -1;
                start = 1;
            }

            int result = 0;
            for (int i = start; i < text.Length; i++)
            {
                int digit = (int)char.GetNumericValue(text[i]);
                result = result * 10 + sign * digit;
            }
            return result;
        }

        #endregion

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            // code here

            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            answer = new string[0];
            string line = "";

            for (int i = 0; i < words.Length; i++)
            {
                if (line.Length == 0)
                {
                    line = words[i];
                }
                else if (line.Length + 1 + words[i].Length <= lineSize)
                {
                    line = line + " " + words[i];
                }
                else
                {
                    Array.Resize(ref answer, answer.Length + 1);
                    answer[answer.Length - 1] = line;
                    line = words[i];
                }
            }

            if (line.Length > 0)
            {
                Array.Resize(ref answer, answer.Length + 1);
                answer[answer.Length - 1] = line;
            }

            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;

            // code here

            bool[] remove = new bool[text.Length];
            int i = 0;
            while (i < text.Length)
            {
                if (char.IsLetter(text[i]))
                {
                    int start = i;
                    while (i < text.Length && (char.IsLetter(text[i]) || text[i] == '-' || text[i] == '\''))
                    {
                        i++;
                    }
                    string word = text.Substring(start, i - start);

                    if (word.Contains(sequence))
                    {
                        for (int k = start; k < i; k++)
                        {
                            remove[k] = true;
                        }

                        int left = start - 1;
                        while (left >= 0 && char.IsPunctuation(text[left]) && text[left] != '.' && text[left] != '!' && text[left] != '?')
                        {
                            remove[left] = true;
                            left--;
                        }

                        int right = i;
                        while (right < text.Length && char.IsPunctuation(text[right]) && text[right] != '.' && text[right] != '!' && text[right] != '?')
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

            string result = "";
            for (int j = 0; j < text.Length; j++)
            {
                if (!remove[j])
                {
                    result = result + text[j];
                }
            }

            string[] parts = result.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            answer = string.Join(" ", parts).Trim();

            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;

            // code here

            string[] words = GetWords(text);
            char[] letters = new char[0];
            int[] counts = new int[0];

            for (int i = 0; i < words.Length; i++)
            {
                char first = char.ToLower(words[i][0]);
                int index = Array.IndexOf(letters, first);
                if (index == -1)
                {
                    Array.Resize(ref letters, letters.Length + 1);
                    Array.Resize(ref counts, counts.Length + 1);
                    letters[letters.Length - 1] = first;
                    counts[counts.Length - 1] = 1;
                }
                else
                {
                    counts[index]++;
                }
            }

            for (int i = 0; i < letters.Length - 1; i++)
            {
                for (int j = 0; j < letters.Length - 1 - i; j++)
                {
                    if (counts[j] < counts[j + 1] || (counts[j] == counts[j + 1] && letters[j] > letters[j + 1]))
                    {
                        int tempCount = counts[j];
                        counts[j] = counts[j + 1];
                        counts[j + 1] = tempCount;

                        char tempLetter = letters[j];
                        letters[j] = letters[j + 1];
                        letters[j + 1] = tempLetter;
                    }
                }
            }

            answer = new (char, double)[letters.Length];
            for (int i = 0; i < letters.Length; i++)
            {
                answer[i] = (letters[i], (double)counts[i] / words.Length);
            }

            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;

            // code here

            string[] numbers = GetNumbers(text);
            for (int i = 0; i < numbers.Length; i++)
            {
                answer += Parse(numbers[i]);
            }

            // end

            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here

            int n = symbols.Length;
            words = new string[n][];
            int[] scores = new int[n];

            for (int i = 0; i < n; i++)
            {
                string[] playerWords = new string[0];
                string current = "";

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    char c = symbols[i][j];
                    if (char.IsLetter(c))
                    {
                        current = current + c;
                    }
                    else
                    {
                        if (current.Length > 0)
                        {
                            Array.Resize(ref playerWords, playerWords.Length + 1);
                            playerWords[playerWords.Length - 1] = current;
                            current = "";
                        }
                    }
                }

                if (current.Length > 0)
                {
                    Array.Resize(ref playerWords, playerWords.Length + 1);
                    playerWords[playerWords.Length - 1] = current;
                }

                words[i] = playerWords;
                scores[i] = playerWords.Length;
            }

            if (n > 0)
            {
                int[] sorted = new int[n];
                Array.Copy(scores, sorted, n);
                Array.Sort(sorted);

                double median;
                if (n % 2 == 1)
                {
                    median = sorted[n / 2];
                }
                else
                {
                    median = (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
                }

                answer = sorted[n - 1] - median;
            }

            // end

            return answer;
        }
    }
}
