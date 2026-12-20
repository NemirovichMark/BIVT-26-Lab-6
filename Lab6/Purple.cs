using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)

        const string pattern = @"\b\p{L}+([-'`]\p{L}+)*\b";

        public string Reverse(string text, int start, int end)
        {
            char[] a = new char[end - start + 1];

            for (int i = 0; i < a.Length; i++)
            {
                a[i] = text[end - i];
            }

            return new string(a);
        }
        public string AddSpaces(string input, int lineSize)
        {
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int n = words.Length - 1;
            if (n <= 0)
            {
                return input.Trim();
            }

            int k = lineSize;
            for (int i = 0; i < words.Length; i++)
            {
                k -= words[i].Length;
            }

            if (k <= n)
            {
                return string.Join(" ", words);
            }

            StringBuilder s = new StringBuilder(words[0]);

            for (int i = 0; i < n; i++)
            {
                int c = k / n;
                if (i < k % n)
                {
                    c++;
                }

                s.Append(' ', c);
                s.Append(words[i + 1]);
            }

            return s.ToString();
        }
        public char[] GetUnmatchedCodes(string text, int n)
        {
            char[] codes = new char[126 - 32 + 1];
            int k = 0;

            for (int i = 32; i <= 126 && k < n; i++)
            {
                if (!text.Contains((char)i))
                {
                    codes[k] = (char)i;
                    k++;
                }
            }

            Array.Resize(ref codes, k);
            return codes;
        }
        public string[] GetWords(string text)
        {
            MatchCollection matches = Regex.Matches(text, pattern);
            string[] words = new string[matches.Count];

            for (int i = 0; i < words.Length; i++)
            {
                words[i] = matches[i].Value;
            }

            return words;
        }
        public string[] GetPairs(string text)
        {
            string[] pairs = new string[text.Length];
            int k = 0;

            MatchCollection parts = Regex.Matches(text, @"\p{L}{2,}");
            for (int i = 0; i < parts.Count; i++)
            {
                string s = parts[i].Value;
                for (int j = 0; j < s.Length - 1; j++)
                {
                    pairs[k] = s.Substring(j, 2);
                    k++;
                }
            }

            Array.Resize(ref pairs, k);
            return pairs;
        }

        public string GetText(char[] a)
        {
            StringBuilder s = new StringBuilder();
            string digits = "0123456789";
            bool end = false;
            bool quotes = false;

            for (int i = 0; i < a.Length; i++)
            {
                char c = a[i];
                if (end)
                {
                    if (string.IsNullOrWhiteSpace(new string(c, 1)))
                    {
                        continue;
                    }

                    if (!".!?»”)]".Contains(c) && !(c == '"' && quotes))
                    {
                        s.AppendLine();
                        end = false;
                    }
                }

                s.Append(c);
                if (c == '"')
                {
                    quotes = !quotes;
                }

                if (c == '.' && i > 0 && i < a.Length - 1 &&
                    digits.Contains(a[i - 1]) && digits.Contains(a[i + 1]))
                {
                    continue;
                }

                if (".!?".Contains(c))
                {
                    end = true;
                }
            }

            return s.ToString();
        }

        #endregion

        public string Task1(string text)
        {
            string answer;

            // code here
            answer = Regex.Replace(text, pattern, m => Reverse(text, m.Index, m.Index + m.Length - 1));
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer;

            // code here
            string[] w = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            answer = new string[w.Length];

            int k = 0;
            int i = 0;

            while (i < w.Length)
            {
                int start = i;
                int len = w[i].Length;
                i++;

                while (i < w.Length && len + 1 + w[i].Length <= lineSize)
                {
                    len += 1 + w[i].Length;
                    i++;
                }

                string s = string.Join(" ", w, start, i - start);
                if (i < w.Length)
                {
                    s = AddSpaces(s, lineSize);
                }

                answer[k] = s;
                k++;
            }

            Array.Resize(ref answer, k);
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = text;

            // code here
            char[] codes = GetUnmatchedCodes(text, n);
            string[] pairs = GetPairs(text).GroupBy(x => x)
                                           .OrderByDescending(x => x.Count())
                                           .Take(codes.Length)
                                           .Select(x => x.Key).ToArray();

            table = new (string, char)[pairs.Length];

            for (int i = 0; i < pairs.Length; i++)
            {
                table[i] = (pairs[i], codes[i]);
                answer = answer.Replace(pairs[i], new string(codes[i], 1));
            }
            // end

            return answer;
        }
        public int[,] Task4(string text)
        {
            int[,] answer;

            // code here
            string[] words = GetWords(text.ToLower());
            string vowels = "аеёиоуыэюяaeiouy";
            int[] a = new int[words.Length];
            int max = 0;

            for (int i = 0; i < words.Length; i++)
            {
                int c = 0;
                for (int j = 0; j < words[i].Length; j++)
                {
                    if (vowels.Contains(words[i][j]))
                    {
                        c++;
                    }
                }

                if (c == 0)
                {
                    c = 1;
                }

                a[i] = c;
                if (c > max)
                {
                    max = c;
                }
            }

            answer = new int[max, 2];
            for (int i = 0; i < max; i++)
            {
                answer[i, 0] = i + 1;
            }

            for (int i = 0; i < a.Length; i++)
            {
                answer[a[i] - 1, 1]++;
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;

            // code here
            int n = symbols.Length;
            texts = new string[n];
            Array.Resize(ref words, n);

            for (int i = 0; i < n; i++)
            {
                texts[i] = GetText(symbols[i]);

                if (words[i] == null)
                {
                    words[i] = new string[0];
                }

                string[] old = words[i].Select(x => x.ToLower()).Distinct().ToArray();
                string[] a = GetWords(texts[i].ToLower());
                words[i] = old.Union(a).ToArray();
                answer += words[i].Length - old.Length;
            }
            // end

            return answer;
        }
    }
}
