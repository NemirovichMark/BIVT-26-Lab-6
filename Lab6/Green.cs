using System;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Green
    {
        #region

        private bool IsLetter(char c)
        {
            return Regex.IsMatch(new string(c, 1), @"\p{L}");
        }

        public string[] GetWords(string text)
        {
            string[] words = new string[text.Length];
            string word = "";
            string links = "-'’`";
            int size = 0;
            bool hasDigit = false;

            text += " ";
            foreach (char c in text)
            {
                if (IsLetter(c) || links.Contains(c))
                {
                    word += c;
                }
                else if (c >= '0' && c <= '9')
                {
                    hasDigit = true;
                }
                else
                {
                    word = word.Trim(links.ToCharArray());
                    if (word.Length > 0 && !hasDigit)
                    {
                        words[size] = word;
                        size++;
                    }
                    word = "";
                    hasDigit = false;
                }
            }

            Array.Resize(ref words, size);
            return words;
        }

        private int LetterNumber(char c)
        {
            string alphabet = "abcdefghijklmnopqrstuvwxyzабвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            for (int i = 0; i < alphabet.Length; i++)
            {
                if (alphabet[i] == c)
                    return i;
            }
            return alphabet.Length + c;
        }

        public int CompareStrings(string str1, string str2)
        {
            string a = str1.ToLowerInvariant();
            string b = str2.ToLowerInvariant();

            for (int i = 0; i < a.Length && i < b.Length; i++)
            {
                int left = LetterNumber(a[i]);
                int right = LetterNumber(b[i]);

                if (left < right)
                    return -1;
                if (left > right)
                    return 1;
            }

            return a.Length - b.Length;
        }

        #endregion

        public (char, double)[] Task1(string text)
        {
            string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            int[] count = new int[alphabet.Length];
            int total = 0;
            text = text.ToLowerInvariant();

            foreach (char c in text)
            {
                if (IsLetter(c))
                    total++;

                int k = alphabet.IndexOf(c);
                if (k >= 0)
                    count[k]++;
            }

            (char, double)[] answer = new (char, double)[alphabet.Length];
            int size = 0;

            for (int i = 0; i < alphabet.Length; i++)
            {
                if (count[i] > 0)
                {
                    double part = (double)count[i] / total;
                    answer[size] = (alphabet[i], part);
                    size++;
                }
            }

            Array.Resize(ref answer, size);
            return answer;
        }

        public char[] Task2(string text)
        {
            string[] words = GetWords(text.ToLowerInvariant());
            string letters = "";
            int[] count = new int[words.Length];

            foreach (string word in words)
            {
                char first = word[0];
                if (!letters.Contains(first))
                    letters += first;

                int k = letters.IndexOf(first);
                count[k]++;
            }

            char[] answer = new char[letters.Length];

            for (int pos = 0; pos < answer.Length; pos++)
            {
                int best = 0;
                for (int i = 1; i < letters.Length; i++)
                {
                    if (count[i] > count[best])
                        best = i;
                    else if (count[i] == count[best] &&
                             LetterNumber(letters[i]) < LetterNumber(letters[best]))
                        best = i;
                }

                answer[pos] = letters[best];
                count[best] = 0;
            }

            return answer;
        }

        public string[] Task3(string text, string sequence)
        {
            string[] words = GetWords(text);
            string[] answer = new string[words.Length];
            int size = 0;

            foreach (string word in words)
            {
                if (word.Contains(sequence) && Array.IndexOf(answer, word) == -1)
                {
                    answer[size] = word;
                    size++;
                }
            }

            Array.Resize(ref answer, size);
            return answer;
        }

        public string[] Task4(string surnames)
        {
            string[] answer = surnames.Split(',', StringSplitOptions.TrimEntries |
                                                  StringSplitOptions.RemoveEmptyEntries);

            for (int end = answer.Length - 1; end > 0; end--)
            {
                for (int i = 0; i < end; i++)
                {
                    if (CompareStrings(answer[i], answer[i + 1]) > 0)
                    {
                        string temp = answer[i];
                        answer[i] = answer[i + 1];
                        answer[i + 1] = temp;
                    }
                }
            }

            return answer;
        }

        public (int, double) Task5(char[][] symbols, out string[][] sentences)
        {
            sentences = new string[symbols.Length][];
            int sum = 0;
            int max = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                string[] parts = new string[symbols[i].Length];
                string sentence = "";
                int size = 0;

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    char c = symbols[i][j];
                    sentence += c;

                    if (c == '.' && j > 0 && j < symbols[i].Length - 1 &&
                        char.IsDigit(symbols[i][j - 1]) && char.IsDigit(symbols[i][j + 1]))
                        continue;

                    if (c == '.' || c == '!' || c == '?')
                    {
                        sentence = sentence.Trim();
                        if (sentence.Length > 1)
                        {
                            parts[size] = sentence;
                            size++;
                        }
                        sentence = "";
                    }
                }

                Array.Resize(ref parts, size);
                sentences[i] = parts;
                sum += size;
                if (size > max)
                    max = size;
            }

            double average = 0;
            if (symbols.Length > 0)
                average = (double)sum / symbols.Length;

            return (max, average);
        }
    }
}
