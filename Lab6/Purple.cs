using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region place for your methods (4+)

        public string Reverse(string text, int start, int end)
        {
            if (string.IsNullOrEmpty(text) || start < 0 || end >= text.Length || start > end)
                return null;

            char[] a = text.ToCharArray();
            while (start < end)
            {
                char t = a[start];
                a[start] = a[end];
                a[end] = t;
                start++;
                end--;
            }
            return new string(a);
        }

        public string AddSpaces(string input, int lineSize)
        {
            if (string.IsNullOrWhiteSpace(input) || lineSize <= 0)
                return null;

            string[] w = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (w.Length <= 1)
                return input.Trim();

            int letters = w.Sum(x => x.Length);
            int need = lineSize - letters;
            if (need <= 0)
                return string.Join(" ", w);

            int gaps = w.Length - 1;
            int baseSp = need / gaps;
            int extra = need % gaps;

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < w.Length; i++)
            {
                sb.Append(w[i]);
                if (i < gaps)
                    sb.Append(' ', baseSp + (i < extra ? 1 : 0));
            }
            return sb.ToString();
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (text == null || n <= 0)
                return null;

            char[] codes = new char[n];
            int k = 0;
            for (int c = 32; c <= 126 && k < n; c++)
            {
                char ch = (char)c;
                if (!text.Contains(ch))
                    codes[k++] = ch;
            }
            return k == n ? codes : null;
        }

        public string[] GetWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            string[] parts = Regex.Split(text, @"[^\p{L}\d'-]+");
            string[] res = parts
                .Select(p => p.Trim('-', '\''))
                .Where(p => p.Length > 0 && p.Any(char.IsLetter) && p.All(c => char.IsLetter(c) || c == '-' || c == '\''))
                .ToArray();

            return res;
        }

        private int CountSyllables(string w)
        {
            const string vowels = "аеёиоуыэюяaeiouy";
            int cnt = 0;
            foreach (char c in w.ToLower())
            {
                if (vowels.Contains(c))
                    cnt++;
            }
            return cnt == 0 ? 1 : cnt;
        }

        private string FormatArticle(char[] arr)
        {
            if (arr == null || arr.Length == 0)
                return string.Empty;

            string raw = new string(arr);
            StringBuilder sb = new StringBuilder();
            int start = 0;

            for (int i = 0; i < raw.Length; i++)
            {
                bool isDecimalDot = raw[i] == '.' && i > 0 && i + 1 < raw.Length
                    && char.IsDigit(raw[i - 1]) && char.IsDigit(raw[i + 1]);

                if ((raw[i] == '.' || raw[i] == '!' || raw[i] == '?') && !isDecimalDot)
                {
                    string sent = raw.Substring(start, i - start + 1).Trim();
                    if (sent.Length > 0)
                    {
                        if (sb.Length > 0) sb.Append(Environment.NewLine);
                        sb.Append(sent);
                    }
                    start = i + 1;
                }
            }

            if (start < raw.Length)
            {
                string tail = raw.Substring(start).Trim();
                if (tail.Length > 0)
                {
                    if (sb.Length > 0) sb.Append(Environment.NewLine);
                    sb.Append(tail);
                }
            }

            return sb.ToString();
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            if (text == null) return null;
            if (text.Length == 0) return string.Empty;

            answer = text;
            int i = 0;
            while (i < answer.Length)
            {
                if (char.IsLetterOrDigit(answer[i]) || answer[i] == '-' || answer[i] == '\'')
                {
                    int start = i;
                    while (i < answer.Length && (char.IsLetterOrDigit(answer[i]) || answer[i] == '-' || answer[i] == '\''))
                        i++;

                    int l = start;
                    int r = i - 1;
                    while (l <= r && (answer[l] == '-' || answer[l] == '\'')) l++;
                    while (r >= l && (answer[r] == '-' || answer[r] == '\'')) r--;

                    if (l <= r)
                    {
                        bool onlyWord = true;
                        for (int j = l; j <= r; j++)
                        {
                            if (char.IsDigit(answer[j]))
                            {
                                onlyWord = false;
                                break;
                            }
                        }
                        if (onlyWord)
                            answer = Reverse(answer, l, r);
                    }
                }
                else
                {
                    i++;
                }
            }
            // end

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            if (string.IsNullOrWhiteSpace(text) || lineSize <= 0)
                return null;

            string[] w = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (w.Length == 0 || w.Any(x => x.Length > lineSize))
                return null;

            string[] lines = new string[w.Length];
            int k = 0;
            string cur = w[0];

            for (int i = 1; i < w.Length; i++)
            {
                if (cur.Length + 1 + w[i].Length <= lineSize)
                {
                    cur += " " + w[i];
                }
                else
                {
                    lines[k++] = AddSpaces(cur, lineSize);
                    cur = w[i];
                }
            }
            lines[k++] = cur;

            Array.Resize(ref lines, k);
            answer = lines;
            // end

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (text == null || n < 0)
                return null;

            if (n == 0 || text.Length < 2)
            {
                table = Array.Empty<(string, char)>();
                return text;
            }

            string[] pairs = new string[text.Length - 1];
            int pCnt = 0;
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                    pairs[pCnt++] = text.Substring(i, 2);
            }

            if (pCnt == 0)
            {
                table = Array.Empty<(string, char)>();
                return text;
            }

            string[] top = pairs
                .Take(pCnt)
                .GroupBy(p => p)
                .OrderByDescending(g => g.Count())
                .Take(n)
                .Select(g => g.Key)
                .ToArray();

            char[] codes = GetUnmatchedCodes(text, top.Length);
            if (codes == null)
                return null;

            table = new (string, char)[top.Length];
            answer = text;
            for (int i = 0; i < top.Length; i++)
            {
                table[i] = (top[i], codes[i]);
                answer = answer.Replace(top[i], codes[i].ToString());
            }
            // end

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string[] w = GetWords(text);
            if (w == null || w.Length == 0)
                return null;

            int[] syls = w.Select(CountSyllables).ToArray();
            int max = syls.Max();

            answer = new int[max, 2];
            for (int i = 0; i < max; i++)
                answer[i, 0] = i + 1;

            foreach (int s in syls)
                answer[s - 1, 1]++;
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            if (symbols == null || symbols.Length == 0)
                return 0;

            texts = new string[symbols.Length];
            if (words == null || words.Length != symbols.Length)
                words = new string[symbols.Length][];

            for (int i = 0; i < symbols.Length; i++)
            {
                texts[i] = FormatArticle(symbols[i]);

                string[] oldW = (words[i] ?? Array.Empty<string>())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x.Trim().ToLower())
                    .Distinct()
                    .ToArray();

                string[] foundW = (GetWords(texts[i]) ?? Array.Empty<string>())
                    .Select(x => x.ToLower())
                    .Distinct()
                    .ToArray();

                string[] added = foundW.Except(oldW).ToArray();
                answer += added.Length;
                words[i] = oldW.Concat(added).ToArray();
            }
            // end

            return answer;
        }
    }
}
