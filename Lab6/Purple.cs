using System;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)
        public string Reverse(string text, int start, int end)
        {
            char[] chars = text.ToCharArray();

            if (start != 0 && char.IsDigit(chars[start - 1]))
            {
                return new string(chars);
            }

            Array.Reverse(chars, start, end - start + 1);
            return new string(chars);
        }

        public string AddSpaces(string input, int lineSize)
        {
            string[] w = input.Split(' ');
            int sp = lineSize - input.Replace(" ", "").Length;
            int n = w.Length - 1;

            if (n == 0)
                return input;

            int k = sp / n;
            int r = sp % n;

            string s = "";

            for (int i = 0; i < n; i++)
                s += w[i] + new string(' ', k + (i < r ? 1 : 0));

            return s + w[n];
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (text == null || n < 0)
                return null;

            char[] a = new char[n];
            int k = 0;

            for (int i = 32; i <= 126 && k < n; i++)
                if (!text.Contains((char)i))
                    a[k++] = (char)i;

            return k == n ? a : null;
        }

        public string[] GetWords(string text)
        {
            if (text == null)
                return null;

            char[] punc = { '.', '!', '?', ',', ':', '"', ';', '–', '(', ')', '[', ']', '{', '}', '/' };

            string[] words = text
                .Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(word => word.Trim(punc))
                .Where(word => word != "")
                .Where(word => word.All(ch => char.IsLetter(ch) || ch == '-' || ch == '\''))
                .ToArray();

            return words;
        }





        #endregion


        public string Task1(string text)
        {
            string answer = null;

            // code here
            int i = 0;

            while (i < text.Length)
            {
                if (char.IsLetter(text[i]))
                {
                    int start = i;
                    while (i < text.Length && (char.IsLetter(text[i]) || text[i] == '-' || text[i] == '\''))
                        i++;

                    text = Reverse(text, start, i - 1);
                }
                else
                {
                    i++;
                }
            }

            // end

            return text;
        }

        public string[] Task2(string text, int lineSize)
        {
            if (string.IsNullOrWhiteSpace(text) || lineSize <= 0)
                return null;

            string[] w = text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            string[] a = new string[w.Length];
            int n = 0, i = 0;

            while (i < w.Length)
            {
                int j = i;
                int len = 0;

                while (j < w.Length && len + w[j].Length + (j - i) <= lineSize)
                {
                    len += w[j].Length;
                    j++;
                }

                if (j == i)
                    return null;

                string s = string.Join(" ", w.Skip(i).Take(j - i));

                if (j == w.Length || j - i == 1)
                    a[n++] = s;
                else
                    a[n++] = AddSpaces(s, lineSize);

                i = j;
            }

            string[] answer = new string[n];
            Array.Copy(a, answer, n);

            return answer;
        }



        public string Task3(string text, int n, out (string, char)[] table)
        {
            table = null;

            if (text == null || n < 0)
                return null;

            if (n == 0)
            {
                table = new (string, char)[0];
                return text;
            }

            char[] codes = GetUnmatchedCodes(text, n);

            if (codes == null)
                return null;

            string[] p = new string[text.Length];
            int[] c = new int[text.Length];
            int count = 0;

            for (int i = 0; i < text.Length - 1; i++)
            {
                if (!char.IsLetter(text[i]) || !char.IsLetter(text[i + 1]))
                    continue;

                string s = text.Substring(i, 2);
                int j = 0;

                while (j < count && p[j] != s)
                    j++;

                if (j == count)
                {
                    p[count] = s;
                    c[count] = 0;
                    count++;
                }

                c[j]++;
            }

            if (count < n)
                return null;


            for (int i = 1; i < count; i++)
            {
                string tempP = p[i];
                int tempC = c[i];

                int j = i - 1;

                while (j >= 0 && c[j] < tempC)
                {
                    p[j + 1] = p[j];
                    c[j + 1] = c[j];
                    j--;
                }

                p[j + 1] = tempP;
                c[j + 1] = tempC;
            }

            table = new (string, char)[n];
            string answer = text;

            for (int i = 0; i < n; i++)
            {
                table[i] = (p[i], codes[i]);
                answer = answer.Replace(p[i], codes[i].ToString());
            }

            return answer;
        }

        public int[,] Task4(string text)
        {
            if (text == null)
                return null;

            string[] words = GetWords(text);

            if (words == null || words.Length == 0)
                return null;

            string gl = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";

            int[] sl = new int[words.Length];
            int max = 1;

            for (int i = 0; i < words.Length; i++)
            {
                int k = 0;

                for (int j = 0; j < words[i].Length; j++)
                {
                    if (gl.IndexOf(words[i][j]) >= 0)
                        k++;
                }

                sl[i] = Math.Max(1, k);

                if (sl[i] > max)
                    max = sl[i];
            }

            int[] cnt = new int[max + 1];

            for (int i = 0; i < sl.Length; i++)
                cnt[sl[i]]++;

            int[,] answer = new int[max, 2];

            for (int i = 1; i <= max; i++)
            {
                answer[i - 1, 0] = i;
                answer[i - 1, 1] = cnt[i];
            }

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            texts = null;

            if (symbols == null || words == null || symbols.Length != words.Length)
                return 0;

            texts = new string[symbols.Length];
            int answer = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null)
                    return 0;

                string s = new string(symbols[i]);
                StringBuilder sb = new StringBuilder();

                for (int j = 0; j < s.Length; j++)
                {
                    sb.Append(s[j]);

                    if (s[j] == '.' || s[j] == '!' || s[j] == '?')
                    {
                        if (s[j] == '.' && j > 0 && j + 1 < s.Length &&
                            char.IsDigit(s[j - 1]) && char.IsDigit(s[j + 1]))
                            continue;

                        int k = j + 1;

                        while (k < s.Length && char.IsWhiteSpace(s[k]))
                            k++;

                        if (k < s.Length)
                        {
                            while (sb.Length > 0 && sb[sb.Length - 1] == ' ')
                                sb.Length--;

                            sb.Append("\r\n");
                            j = k - 1;
                        }
                    }
                }

                texts[i] = sb.ToString().Trim();

                string[] w = GetWords(texts[i]);

                if (words[i] == null)
                    words[i] = new string[0];

                string[] old = words[i]
                    .Where(x => x != null)
                    .Select(x => x.ToLower())
                    .ToArray();

                string[] add = w
                    .Select(x => x.ToLower())
                    .Distinct()
                    .Where(x => !old.Contains(x))
                    .ToArray();

                answer += add.Length;
                words[i] = old.Concat(add).ToArray();
            }

            return answer;
        }
    }
}
