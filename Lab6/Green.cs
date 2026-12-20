using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab6
{
    public class Green
    {
        #region place for your methods (2+)

        private static bool IsRussianLetter(char c)
        {
            return (c >= 'а' && c <= 'я') || c == 'ё';
        }

        private static int AlphabetIndex(char c)
        {
            const string russian = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            int idx = russian.IndexOf(c);
            if (idx >= 0)
                return idx;
            if (c >= 'a' && c <= 'z')
                return 100 + (c - 'a');
            return 200 + c;
        }

        private static bool IsWord(string token)
        {
            bool hasLetter = false;
            foreach (char c in token)
            {
                if (char.IsLetter(c))
                    hasLetter = true;
                else if (c != '-' && c != '\'' && c != '`')
                    return false;
            }
            return hasLetter;
        }

        public string[] GetWords(string text)
        {
            var words = new List<string>();
            var sb = new StringBuilder();

            foreach (char c in text)
            {
                if (char.IsLetterOrDigit(c) || c == '-' || c == '\'' || c == '`')
                {
                    sb.Append(c);
                }
                else
                {
                    string token = sb.ToString();
                    if (IsWord(token))
                        words.Add(token);
                    sb.Clear();
                }
            }

            string last = sb.ToString();
            if (IsWord(last))
                words.Add(last);

            return words.ToArray();
        }

        public int CompareStrings(string str1, string str2)
        {
            int len = Math.Min(str1.Length, str2.Length);
            for (int i = 0; i < len; i++)
            {
                char a = char.ToLowerInvariant(str1[i]);
                char b = char.ToLowerInvariant(str2[i]);
                if (a != b)
                    return a.CompareTo(b);
            }
            return str1.Length.CompareTo(str2.Length);
        }

        private static string[] SplitSentences(string text)
        {
            var result = new List<string>();
            var sb = new StringBuilder();
            int n = text.Length;

            for (int i = 0; i < n; i++)
            {
                char c = text[i];
                sb.Append(c);

                bool isEnd = false;
                if (c == '.')
                {
                    isEnd = i + 1 >= n || char.IsWhiteSpace(text[i + 1]);
                }
                else if (c == '!' || c == '?')
                {
                    isEnd = true;
                }

                if (isEnd)
                {
                    while (i + 1 < n && (text[i + 1] == '!' || text[i + 1] == '?' ||
                           (text[i + 1] == '.' && (i + 2 >= n || char.IsWhiteSpace(text[i + 2])))))
                    {
                        i++;
                        sb.Append(text[i]);
                    }

                    string sentence = sb.ToString().Trim();
                    if (sentence.Length > 0)
                        result.Add(sentence);
                    sb.Clear();
                }
            }

            string tail = sb.ToString().Trim();
            if (tail.Length > 0)
                result.Add(tail);

            return result.ToArray();
        }

        #endregion
        
        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer = null;
            
            // code here
            int allLetters = 0;
            var counts = new Dictionary<char, int>();

            foreach (char raw in text)
            {
                char c = char.ToLowerInvariant(raw);
                if (!char.IsLetter(c))
                    continue;

                allLetters++;
                if (IsRussianLetter(c))
                {
                    if (!counts.ContainsKey(c))
                        counts[c] = 0;
                    counts[c]++;
                }
            }

            if (allLetters == 0)
                return new (char, double)[0];

            var letters = counts.Keys.ToList();
            letters.Sort((a, b) => AlphabetIndex(a).CompareTo(AlphabetIndex(b)));

            answer = letters
                .Select(c => (c, counts[c] / (double)allLetters))
                .ToArray();
            // end

            return answer;
        }
        public char[] Task2(string text)
        {
            char[] answer = null;
            
            // code here
            var counts = new Dictionary<char, int>();
            foreach (string word in GetWords(text))
            {
                char? first = null;
                foreach (char ch in word)
                {
                    if (char.IsLetter(ch))
                    {
                        first = char.ToLowerInvariant(ch);
                        break;
                    }
                }
                if (first.HasValue)
                {
                    if (!counts.ContainsKey(first.Value))
                        counts[first.Value] = 0;
                    counts[first.Value]++;
                }
            }

            var letters = counts.Keys.ToList();
            letters.Sort((a, b) =>
            {
                int byCount = counts[b].CompareTo(counts[a]);
                if (byCount != 0)
                    return byCount;
                return a.CompareTo(b);
            });

            answer = letters.ToArray();
            // end

            return answer;
        }
        public string[] Task3(string text, string sequence)
        {
            string[] answer = null;
            
            // code here
            var result = new List<string>();
            var seen = new HashSet<string>();

            foreach (string word in GetWords(text))
            {
                if (word.Contains(sequence, StringComparison.Ordinal) && seen.Add(word))
                    result.Add(word);
            }

            answer = result.ToArray();
            // end

            return answer;
        }
        public string[] Task4(string surnames)
        {
            string[] answer = null;
            
            // code here
            var list = new List<string>();
            foreach (string part in surnames.Split(','))
            {
                string s = part.Trim();
                if (s.Length > 0)
                    list.Add(s);
            }

            for (int i = 1; i < list.Count; i++)
            {
                string key = list[i];
                int j = i - 1;
                while (j >= 0 && CompareStrings(list[j], key) > 0)
                {
                    list[j + 1] = list[j];
                    j--;
                }
                list[j + 1] = key;
            }

            answer = list.ToArray();
            // end

            return answer;
        }
        public (int, double) Task5(char[][] symbols, out string[][] sentences)
        {
            (int, double) answer = (0, 0d);
            sentences = null;

            // code here
            sentences = new string[symbols.Length][];
            int total = 0;
            int max = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                string message = new string(symbols[i] ?? Array.Empty<char>());
                string[] parts = SplitSentences(message);
                sentences[i] = parts;
                total += parts.Length;
                if (parts.Length > max)
                    max = parts.Length;
            }

            double average = symbols.Length == 0 ? 0d : (double)total / symbols.Length;
            answer = (max, average);
            // end
            
            return answer;
        }
    }
}
