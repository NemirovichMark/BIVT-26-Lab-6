using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab6
{
    public class Green
    {
        #region  place for your methods (2+)

        public string[] GetWords(string text)
        {
            var words = new List<string>();
            string word = "";

            foreach (char c in text + " ")
            {
                if (char.IsLetterOrDigit(c) || c == '-' || c == '\'')
                {
                    word += c;
                }
                else
                {
                    if (word.Any(char.IsLetter) && !word.Any(char.IsDigit)) words.Add(word);
                    word = "";
                }
            }

            return words.ToArray();
        }

        public int CompareStrings(string str1, string str2)
        {
            for (int i = 0; i < str1.Length && i < str2.Length; i++)
            {
                double a = char.ToLower(str1[i]);
                double b = char.ToLower(str2[i]);
                if (a == 'ё') a = 'е' + 0.5;
                if (b == 'ё') b = 'е' + 0.5;
                if (a < b) return -1;
                if (a > b) return 1;
            }

            if (str1.Length < str2.Length) return -1;
            if (str1.Length > str2.Length) return 1;
            return 0;
        }

        #endregion

        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer = null;

            string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            int[] counts = new int[alphabet.Length];
            int total = 0;

            if (string.IsNullOrEmpty(text)) return answer;

            foreach (char c in text)
            {
                if (char.IsLetter(c)) total++;
                int index = alphabet.IndexOf(char.ToLower(c));
                if (index >= 0) counts[index]++;
            }

            var list = new List<(char, double)>();
            for (int i = 0; i < alphabet.Length; i++)
            {
                if (counts[i] > 0)
                    list.Add((alphabet[i], (double)counts[i] / total));
            }
            answer = list.ToArray();

            return answer;
        }
        public char[] Task2(string text)
        {
            char[] answer = null;

            if (string.IsNullOrEmpty(text)) return answer;

            string alphabet = "abcdefghijklmnopqrstuvwxyzабвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            int[] counts = new int[alphabet.Length];

            foreach (string word in GetWords(text))
            {
                int index = alphabet.IndexOf(char.ToLower(word[0]));
                if (index >= 0) counts[index]++;
            }

            var list = new List<char>();
            for (int n = GetWords(text).Length; n > 0; n--)
            {
                for (int i = 0; i < alphabet.Length; i++)
                {
                    if (counts[i] == n) list.Add(alphabet[i]);
                }
            }
            answer = list.ToArray();

            return answer;
        }
        public string[] Task3(string text, string sequence)
        {
            string[] answer = null;

            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(sequence)) return answer;

            var list = new List<string>();
            foreach (string word in GetWords(text))
            {
                if (word.Contains(sequence) && !list.Contains(word))
                    list.Add(word);
            }
            answer = list.ToArray();

            return answer;
        }
        public string[] Task4(string surnames)
        {
            string[] answer = null;

            if (string.IsNullOrEmpty(surnames)) return answer;

            answer = surnames.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            for (int i = 0; i < answer.Length; i++)
            {
                for (int j = 0; j < answer.Length - 1 - i; j++)
                {
                    if (CompareStrings(answer[j], answer[j + 1]) > 0)
                        (answer[j], answer[j + 1]) = (answer[j + 1], answer[j]);
                }
            }

            return answer;
        }
        public (int, double) Task5(char[][] symbols, out string[][] sentences)
        {
            (int, double) answer = (0, 0d);
            sentences = null;

            if (symbols == null || symbols.Length == 0) return answer;

            string ends = ".!?";
            sentences = new string[symbols.Length][];
            int max = 0;
            int total = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                var list = new List<string>();
                string current = "";

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    char c = symbols[i][j];

                    current += c;

                    if (!ends.Contains(c)) continue;

                    if (j + 1 < symbols[i].Length)
                    {
                        char next = symbols[i][j + 1];
                        if (ends.Contains(next) || char.IsDigit(next)) continue;
                    }

                    if (current.Trim().Length > 1) list.Add(current.Trim());
                    current = "";
                }

                sentences[i] = list.ToArray();
                total += list.Count;
                if (list.Count > max) max = list.Count;
            }

            answer = (max, (double)total / symbols.Length);

            return answer;
        }
    }
}
