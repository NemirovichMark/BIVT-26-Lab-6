using System;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        #region place for your methods (4+)

        private bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'' || c == '`';
        }

        public string Reverse(string text, int start, int end)
        {
            if (text == null || start < 0 || end >= text.Length || start >= end)
            {
                return text;
            }

            char[] a = text.ToCharArray();
            while (start < end)
            {
                char temp = a[start];
                a[start] = a[end];
                a[end] = temp;
                start++;
                end--;
            }

            return new string(a);
        }

        public string AddSpaces(string input, int lineSize)
        {
            if (input == null)
            {
                return null;
            }

            input = input.Trim();
            string[] words = input.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length <= 1 || input.Length >= lineSize)
            {
                return input;
            }

            int x = 0;
            for (int i = 0; i < words.Length; i++)
            {
                x += words[i].Length;
            }

            int y = lineSize - x;
            int gaps = words.Length - 1;
            int z = y / gaps;
            int r = y % gaps;

            StringBuilder res = new StringBuilder();
            for (int i = 0; i < words.Length; i++)
            {
                res.Append(words[i]);
                if (i < gaps)
                {
                    int k = z;
                    if (i < r)
                    {
                        k++;
                    }
                    res.Append(' ', k);
                }
            }

            return res.ToString();
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (text == null || n <= 0)
            {
                return new char[0];
            }

            char[] res = new char[n];
            int k = 0;

            for (int i = 32; i <= 126 && k < n; i++)
            {
                char c = (char)i;
                if (text.IndexOf(c) == -1)
                {
                    res[k] = c;
                    k++;
                }
            }

            if (k < n)
            {
                Array.Resize(ref res, k);
            }

            return res;
        }

        private string[] FindTopPairs(string text, int n)
        {
            string[] pairs = new string[0];
            int[] cnt = new int[0];

            for (int i = 0; i < text.Length - 1; i++)
            {
                char c1 = text[i];
                char c2 = text[i + 1];

                if (char.IsLetter(c1) && char.IsLetter(c2))
                {
                    string p = text.Substring(i, 2);
                    int idx = Array.IndexOf(pairs, p);
                    if (idx == -1)
                    {
                        Array.Resize(ref pairs, pairs.Length + 1);
                        Array.Resize(ref cnt, cnt.Length + 1);
                        pairs[pairs.Length - 1] = p;
                        cnt[cnt.Length - 1] = 1;
                    }
                    else
                    {
                        cnt[idx]++;
                    }
                }
            }

            int k = n;
            if (k > pairs.Length)
            {
                k = pairs.Length;
            }

            string[] res = new string[k];
            for (int i = 0; i < k; i++)
            {
                int max = 0;
                for (int j = 1; j < cnt.Length; j++)
                {
                    if (cnt[j] > cnt[max])
                    {
                        max = j;
                    }
                }
                res[i] = pairs[max];
                cnt[max] = -1;
            }

            return res;
        }

        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new string[0];
            }

            string[] words = new string[0];
            int i = 0;

            while (i < text.Length)
            {
                if (IsWordChar(text[i]) || char.IsDigit(text[i]))
                {
                    int x = i;
                    bool hasLetter = false;
                    bool hasDigit = false;

                    while (i < text.Length && (IsWordChar(text[i]) || char.IsDigit(text[i])))
                    {
                        if (char.IsLetter(text[i]))
                        {
                            hasLetter = true;
                        }
                        if (char.IsDigit(text[i]))
                        {
                            hasDigit = true;
                        }
                        i++;
                    }

                    if (hasLetter && !hasDigit)
                    {
                        string word = text.Substring(x, i - x);
                        Array.Resize(ref words, words.Length + 1);
                        words[words.Length - 1] = word;
                    }
                }
                else
                {
                    i++;
                }
            }

            return words;
        }

        private int CountSlog(string word)
        {
            string v = "аеёиоуыэюяaeiouy";
            string s = word.ToLower();
            int k = 0;

            for (int i = 0; i < s.Length; i++)
            {
                if (v.IndexOf(s[i]) != -1)
                {
                    k++;
                }
            }

            if (k == 0)
            {
                return 1;
            }

            return k;
        }

        private string MakeText(char[] a)
        {
            if (a == null || a.Length == 0)
            {
                return string.Empty;
            }

            string s = new string(a).Trim();
            StringBuilder res = new StringBuilder();
            int i = 0;

            while (i < s.Length)
            {
                char c = s[i];
                res.Append(c);

                bool isDotInNumber = c == '.' && i > 0 && i + 1 < s.Length &&
                                     char.IsDigit(s[i - 1]) && char.IsDigit(s[i + 1]);

                if ((c == '.' || c == '!' || c == '?') && !isDotInNumber)
                {
                    while (i + 1 < s.Length &&
                           (s[i + 1] == '.' || s[i + 1] == '!' || s[i + 1] == '?'))
                    {
                        i++;
                        res.Append(s[i]);
                    }

                    while (i + 1 < s.Length && char.IsWhiteSpace(s[i + 1]))
                    {
                        i++;
                    }

                    if (i + 1 < s.Length)
                    {
                        res.Append(Environment.NewLine);
                    }
                }

                i++;
            }

            return res.ToString();
        }

        private int AddWords(string[] oldWords, string[] newWords, out string[] res)
        {
            string[] arr = new string[0];
            int k = 0;

            if (oldWords != null)
            {
                for (int i = 0; i < oldWords.Length; i++)
                {
                    if (!string.IsNullOrEmpty(oldWords[i]))
                    {
                        string word = oldWords[i].ToLower();
                        if (Array.IndexOf(arr, word) == -1)
                        {
                            Array.Resize(ref arr, arr.Length + 1);
                            arr[arr.Length - 1] = word;
                        }
                    }
                }
            }

            for (int i = 0; i < newWords.Length; i++)
            {
                string word = newWords[i].ToLower();
                if (Array.IndexOf(arr, word) == -1)
                {
                    Array.Resize(ref arr, arr.Length + 1);
                    arr[arr.Length - 1] = word;
                    k++;
                }
            }

            res = arr;
            return k;
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            if (text == null)
            {
                return null;
            }

            answer = text;
            int i = 0;

            while (i < answer.Length)
            {
                if (IsWordChar(answer[i]) || char.IsDigit(answer[i]))
                {
                    int x = i;
                    bool hasDigit = false;
                    while (i < answer.Length && (IsWordChar(answer[i]) || char.IsDigit(answer[i])))
                    {
                        if (char.IsDigit(answer[i]))
                        {
                            hasDigit = true;
                        }
                        i++;
                    }

                    if (!hasDigit)
                    {
                        int y = i - 1;
                        while (x < y && !char.IsLetter(answer[x]))
                        {
                            x++;
                        }
                        while (y > x && !char.IsLetter(answer[y]))
                        {
                            y--;
                        }
                        answer = Reverse(answer, x, y);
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
            if (text == null)
            {
                return null;
            }

            string[] words = text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0 || lineSize <= 0)
            {
                return new string[0];
            }

            answer = new string[0];
            string line = words[0];

            for (int i = 1; i < words.Length; i++)
            {
                if (line.Length + 1 + words[i].Length <= lineSize)
                {
                    line = line + " " + words[i];
                }
                else
                {
                    Array.Resize(ref answer, answer.Length + 1);
                    answer[answer.Length - 1] = AddSpaces(line, lineSize);
                    line = words[i];
                }
            }

            Array.Resize(ref answer, answer.Length + 1);
            answer[answer.Length - 1] = line;
            // end

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (text == null)
            {
                table = new (string, char)[0];
                return null;
            }

            answer = text;
            if (n <= 0)
            {
                table = new (string, char)[0];
                return answer;
            }

            char[] codes = GetUnmatchedCodes(text, n);
            string[] pairs = FindTopPairs(text, codes.Length);
            table = new (string, char)[pairs.Length];

            for (int i = 0; i < pairs.Length; i++)
            {
                answer = answer.Replace(pairs[i], codes[i].ToString());
                table[i] = (pairs[i], codes[i]);
            }
            // end

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            if (text == null)
            {
                return null;
            }

            string[] words = GetWords(text);
            if (words.Length == 0)
            {
                return new int[0, 2];
            }

            int max = 0;
            for (int i = 0; i < words.Length; i++)
            {
                int x = CountSlog(words[i]);
                if (x > max)
                {
                    max = x;
                }
            }

            answer = new int[max, 2];
            for (int i = 0; i < max; i++)
            {
                answer[i, 0] = i + 1;
            }

            for (int i = 0; i < words.Length; i++)
            {
                int x = CountSlog(words[i]);
                answer[x - 1, 1]++;
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            if (symbols == null)
            {
                texts = new string[0];
                return 0;
            }

            texts = new string[symbols.Length];
            if (words == null)
            {
                words = new string[symbols.Length][];
            }
            else if (words.Length < symbols.Length)
            {
                Array.Resize(ref words, symbols.Length);
            }

            for (int i = 0; i < symbols.Length; i++)
            {
                texts[i] = MakeText(symbols[i]);
                string[] w = GetWords(texts[i]);
                string[] res;
                answer += AddWords(words[i], w, out res);
                words[i] = res;
            }
            // end

            return answer;
        }
    }
}
