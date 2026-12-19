using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)
        public string Reverse(string text, int start, int end)
        {
            if (string.IsNullOrEmpty(text) || start >= end || start < 0 || end >= text.Length)
                return text;
            char[] a = text.ToCharArray();
            for (int i = start, j = end; i < j; i++, j--)
            {
                char c = a[i];
                a[i] = a[j];
                a[j] = c;
            }
            return new string(a);
        }
        public string AddSpaces(string input, int lineSize)
        {
            if (string.IsNullOrEmpty(input)) return input;
            string[] w = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (w.Length <= 1) return input;
            int tot = 0;
            for (int i = 0; i < w.Length; i++)
                tot += w[i].Length;
            tot = lineSize - tot;
            int g = w.Length - 1;
            int b = tot / g;
            int ex = tot % g;
            string s = "";
            for (int i = 0; i < g; i++)
            {
                s += w[i];
                s += new string(' ', b + (i < ex ? 1 : 0));
            }
            s += w[w.Length - 1];
            return s;
        }
        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (n <= 0) return Array.Empty<char>();
            char[] res = new char[0];
            int cnt = 0;
            for (int c = 32; c <= 126 && cnt < n; c++)
            {
                bool used = false;
                if (!string.IsNullOrEmpty(text))
                {
                    for (int i = 0; i < text.Length; i++)
                    {
                        if (text[i] == (char)c)
                        {
                            used = true;
                            break;
                        }
                    }
                }
                if (!used)
                {
                    Array.Resize(ref res, cnt + 1);
                    res[cnt] = (char)c;
                    cnt++;
                }
            }
            return res;
        }
        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text)) return Array.Empty<string>();
            string[] res = Array.Empty<string>();
            int cnt = 0;
            string sb = "";
            bool hd = false;
            for (int i = 0; i <= text.Length; i++)
            {
                bool l = i < text.Length && (char.IsLetter(text[i]) || text[i] == '-' || text[i] == '\'');
                bool d = i < text.Length && char.IsDigit(text[i]);
                if (l)
                {
                    sb += char.ToLower(text[i]);
                }
                else if (d)
                {
                    hd = true;
                    sb = "";
                }
                else
                {
                    if (sb.Length > 0 && !hd)
                    {
                        Array.Resize(ref res, cnt + 1);
                        res[cnt] = sb;
                        cnt++;
                    }
                    sb = "";
                    hd = false;
                }
            }
            return res;
        }
        private int CountSyllables(string w)
        {
            if (string.IsNullOrEmpty(w)) return 1;
            string v = "аеёиоуыэюяaeiouy";
            int c = 0;
            for (int i = 0; i < w.Length; i++)
            {
                if (v.Contains(w[i])) c++;
            }
            return c == 0 ? 1 : c;
        }
        #endregion
        
        public string Task1(string text)
        {
            string answer = null;
            
            // code here
            string res = text;
            if (string.IsNullOrEmpty(text)) return res;
            int n = text.Length;
            char[] a = text.ToCharArray();
            int st = -1;
            for (int i = 0; i <= n; i++)
            {
                bool ok = i < n && (char.IsLetter(a[i]) || a[i] == '-' || a[i] == '\'' || char.IsDigit(a[i]));
                if (ok)
                {
                    if (st == -1) st = i;
                }
                else if (st != -1)
                {
                    bool hasDigit = false;
                    for (int j = st; j < i; j++)
                        if (char.IsDigit(a[j])) { hasDigit = true; break; }
                    if (!hasDigit)
                        res = Reverse(res, st, i - 1);
                    st = -1;
                }
            }
            answer = res;
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here
            if (string.IsNullOrEmpty(text) || lineSize <= 0)
            {
                answer = Array.Empty<string>();
            }
            else
            {
                string[] w = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (w.Length == 0)
                {
                    answer = Array.Empty<string>();
                }
                else
                {
                    string[] ls = Array.Empty<string>();
                    int cnt = 0;
                    int i = 0;
                    while (i < w.Length)
                    {
                        int st = i;
                        int len = 0;
                        while (i < w.Length)
                        {
                            int add = (i > st ? 1 : 0) + w[i].Length;
                            if (len + add > lineSize && i > st) break;
                            len += add;
                            i++;
                        }
                        int k = i - st;
                        string[] cur = new string[k];
                        for (int j = 0; j < k; j++)
                            cur[j] = w[st + j];
                        string line = (k == 1 || i == w.Length) ? string.Join(" ", cur) : AddSpaces(string.Join(" ", cur), lineSize);
                        Array.Resize(ref ls, cnt + 1);
                        ls[cnt] = line;
                        cnt++;
                    }
                    answer = ls;
                }
            }
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (string.IsNullOrEmpty(text) || n <= 0)
            {
                table = Array.Empty<(string, char)>();
                answer = text;
            }
            else
            {
                int m = text.Length;
                string[] ps = Array.Empty<string>();
                int[] fr = Array.Empty<int>();
                int[] fp = Array.Empty<int>();
                int pc = 0;
                for (int i = 0; i < m - 1; i++)
                {
                    if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                    {
                        string p = text.Substring(i, 2);
                        int idx = -1;
                        for (int j = 0; j < pc; j++)
                        {
                            if (ps[j] == p) { idx = j; break; }
                        }
                        if (idx == -1)
                        {
                            Array.Resize(ref ps, pc + 1);
                            Array.Resize(ref fr, pc + 1);
                            Array.Resize(ref fp, pc + 1);
                            ps[pc] = p;
                            fr[pc] = 1;
                            fp[pc] = i;
                            pc++;
                        }
                        else
                        {
                            fr[idx]++;
                        }
                    }
                }
                int lim = n < pc ? n : pc;
                for (int i = 0; i < lim; i++)
                {
                    int best = i;
                    for (int j = i + 1; j < pc; j++)
                    {
                        if (fr[j] > fr[best] || (fr[j] == fr[best] && fp[j] < fp[best]))
                            best = j;
                    }
                    if (best != i)
                    {
                        (ps[i], ps[best]) = (ps[best], ps[i]);
                        (fr[i], fr[best]) = (fr[best], fr[i]);
                        (fp[i], fp[best]) = (fp[best], fp[i]);
                    }
                }
                char[] cd = GetUnmatchedCodes(text, lim);
                table = new (string, char)[lim];
                for (int i = 0; i < lim; i++)
                    table[i] = (ps[i], cd[i]);
                string cur = text;
                for (int j = 0; j < lim; j++)
                {
                    cur = cur.Replace(table[j].Item1, table[j].Item2.ToString());
                }
                answer = cur;
            }
            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;
            
            // code here
            if (!string.IsNullOrEmpty(text))
            {
                string[] w = GetWords(text);
                if (w.Length > 0)
                {
                    int mx = 0;
                    for (int i = 0; i < w.Length; i++)
                    {
                        int s = CountSyllables(w[i]);
                        if (s > mx) mx = s;
                    }
                    int[] c = new int[mx + 1];
                    for (int i = 0; i < w.Length; i++)
                    {
                        int s = CountSyllables(w[i]);
                        c[s]++;
                    }
                    answer = new int[mx, 2];
                    for (int i = 1; i <= mx; i++)
                    {
                        answer[i - 1, 0] = i;
                        answer[i - 1, 1] = c[i];
                    }
                }
                else answer = new int[0, 0];
            }
            else answer = new int[0, 0];
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;
            
            // code here
            if (symbols == null || symbols.Length == 0)
            {
                words = Array.Empty<string[]>();
                texts = Array.Empty<string>();
                answer = 0;
            }
            else
            {
                int n = symbols.Length;
                texts = new string[n];
                if (words == null) words = new string[n][];
                else if (words.Length < n) Array.Resize(ref words, n);
                int tot = 0;
                for (int i = 0; i < n; i++)
                {
                    string s = new string(symbols[i]);
                    string[] sent = Array.Empty<string>();
                    int sc = 0;
                    string cur = "";
                    for (int j = 0; j < s.Length; j++)
                    {
                        cur += s[j];
                        bool end = (s[j] == '!' || s[j] == '?') || (s[j] == '.' && (j == s.Length - 1 || s[j + 1] == ' '));
                        if (end)
                        {
                            Array.Resize(ref sent, sc + 1);
                            sent[sc] = cur.Trim();
                            sc++;
                            cur = "";
                        }
                    }
                    if (cur.Trim().Length > 0)
                    {
                        Array.Resize(ref sent, sc + 1);
                        sent[sc] = cur.Trim();
                        sc++;
                    }
                    string txt = "";
                    for (int j = 0; j < sent.Length; j++)
                    {
                        if (j > 0) txt += Environment.NewLine;
                        txt += sent[j];
                    }
                    texts[i] = txt;
                    int old = words[i] != null ? words[i].Length : 0;
                    string[] uw = words[i] != null ? words[i] : Array.Empty<string>();
                    int uc = uw.Length;
                    string w = "";
                    bool hd = false;
                    for (int j = 0; j <= s.Length; j++)
                    {
                        bool l = j < s.Length && (char.IsLetter(s[j]) || s[j] == '-' || s[j] == '\'');
                        bool d = j < s.Length && char.IsDigit(s[j]);
                        if (l)
                        {
                            w += char.ToLower(s[j]);
                        }
                        else if (d)
                        {
                            hd = true;
                            w = "";
                        }
                        else
                        {
                            if (w.Length > 0 && !hd)
                            {
                                bool dup = false;
                                for (int k = 0; k < uc; k++)
                                {
                                    if (uw[k] == w) { dup = true; break; }
                                }
                                if (!dup)
                                {
                                    Array.Resize(ref uw, uc + 1);
                                    uw[uc] = w;
                                    uc++;
                                }
                            }
                            w = "";
                            hd = false;
                        }
                    }
                    words[i] = uw;
                    tot += uc - old;
                }
                answer = tot;
            }
            // end
            
            return answer;
        }
    }
}
