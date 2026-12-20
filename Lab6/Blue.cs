using System;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)
        private string[] fw(string t)
        {
            if (string.IsNullOrEmpty(t))
                return new string[0];
            char[] sp = { ' ', ',', '.', '!', '?', ';', ':', '(', ')', '[', ']', '{', '}', '/', '\n', '\r', '\t', '"', '«', '»', '“', '”', '‘', '’' };
            string[] r1 = t.Split(sp, StringSplitOptions.RemoveEmptyEntries);
            string[] r2 = new string[r1.Length];
            int k = 0;
            foreach (string x in r1)
            {
                string w = x.Trim('-', '\'');
                if (w.Length == 0) continue;
                bool ok = true;
                for (int i = 0; i < w.Length; i++)
                {
                    char c = w[i];
                    if (!char.IsLetter(c) && c != '-' && c != '\'')
                    {
                        ok = false;
                        break;
                    }
                }
                if (ok)
                {
                    r2[k] = w;
                    k++;
                }
            }
            string[] res = new string[k];
            for (int i = 0; i < k; i++)
            {
                res[i] = r2[i];
            }
            return res;
        }
        private string[] fn(string t)
        {
            if (string.IsNullOrEmpty(t))
                return new string[0];
            char[] sp = { ' ', '!', '?', ';', ':', '(', ')', '[', ']', '{', '}', '/', '\n', '\r', '\t' };
            string[] tk = t.Split(sp, StringSplitOptions.RemoveEmptyEntries);
            string[] res = new string[0];
            foreach (string x in tk)
            {
                if (chk(x))
                {
                    Array.Resize(ref res, res.Length + 1);
                    res[res.Length - 1] = x;
                }
            }
            return res;
        }
        private bool chk(string s)
        {
            if (string.IsNullOrEmpty(s))
                return false;
            int b = (s[0] == '-' && s.Length > 1) ? 1 : 0;
            for (int i = b; i < s.Length; i++)
            {
                char c = s[i];
                if (!char.IsDigit(c) && c != '.' && c != ',')
                    return false;
            }
            return true;
        }
        private int cv(string t)
        {
            if (string.IsNullOrEmpty(t))
                return 0;

            bool m = false;
            int i = 0;

            if (t[0] == '-')
            {
                m = true;
                i = 1;
            }
            int v = 0;
            while (i < t.Length && char.IsDigit(t[i]))
            {
                v = v * 10 + (t[i] - '0');
                i++;
            }
            return m ? -v : v;
        }
        #endregion

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;
            // code here
            if (string.IsNullOrEmpty(text) || lineSize <= 0)
                return new string[0];
            string[] r1 = text.Split(' ');
            string[] w = new string[0];
            for (int i = 0; i < r1.Length; i++)
            {
                if (r1[i].Length > 0)
                {
                    Array.Resize(ref w, w.Length + 1);
                    w[w.Length - 1] = r1[i];
                }
            }
            if (w.Length == 0)
                return new string[0];
            int k = 1;
            int l = w[0].Length;
            for (int i = 1; i < w.Length; i++)
            {
                if (l + 1 + w[i].Length <= lineSize)
                    l += 1 + w[i].Length;
                else
                {
                    k++;
                    l = w[i].Length;
                }
            }
            answer = new string[k];
            int p = 0;
            string buf = w[0];
            for (int i = 1; i < w.Length; i++)
            {
                if (buf.Length + 1 + w[i].Length <= lineSize)
                {
                    buf += " " + w[i];
                }
                else
                {
                    answer[p++] = buf;
                    buf = w[i];
                }
            }
            answer[p] = buf;
            // end
            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;
            // code here
            if (string.IsNullOrEmpty(text))
                return "";
            bool[] del = new bool[text.Length];
            int i = 0;
            while (i < text.Length)
            {
                if (char.IsLetter(text[i]) || text[i] == '-' || text[i] == '\'')
                {
                    int s = i;
                    while (i < text.Length &&
                          (char.IsLetter(text[i]) ||
                           text[i] == '-' || text[i] == '\''))
                    {
                        i++;
                    }
                    string w = text.Substring(s, i - s);
                    if (w.Contains(sequence))
                    {
                        int lf = s;
                        int rg = i;
                        while (lf > 0 &&
                               char.IsPunctuation(text[lf - 1]) &&
                               text[lf - 1] != '.' &&
                               text[lf - 1] != '!' &&
                               text[lf - 1] != '?')
                        {
                            lf--;
                        }
                        while (rg < text.Length &&
                               char.IsPunctuation(text[rg]) &&
                               text[rg] != '.' &&
                               text[rg] != '!' &&
                               text[rg] != '?')
                        {
                            rg++;
                        }

                        for (int j = lf; j < rg; j++)
                            del[j] = true;
                    }
                }
                else
                {
                    i++;
                }
            }
            string buf = "";
            bool sp = false;
            for (int j = 0; j < text.Length; j++)
            {
                if (del[j])
                    continue;
                if (char.IsWhiteSpace(text[j]))
                    sp = true;
                else
                {
                    if (sp && buf.Length > 0)
                        buf += ' ';
                    sp = false;
                    buf += text[j];
                }
            }
            answer = buf;
            // end
            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;
            // code here
            string[] w = fw(text);
            if (w.Length == 0)
                return new (char, double)[0];
            char[] ls = new char[w.Length];
            int[] cs = new int[w.Length];
            int k = 0;
            foreach (string x in w)
            {
                char ch = char.ToLower(x[0]);
                int ix = 0;
                while (ix < k && ls[ix] != ch)
                    ix++;
                if (ix == k)
                {
                    ls[k] = ch;
                    cs[k] = 1;
                    k++;
                }
                else
                {
                    cs[ix]++;
                }
            }
            answer = new (char, double)[k];
            for (int i = 0; i < k; i++)
            {
                answer[i] = (ls[i], (double)cs[i] / w.Length);
            }
            for (int i = 0; i < k - 1; i++)
            {
                for (int j = 0; j < k - i - 1; j++)
                {
                    if (answer[j].Item2 < answer[j + 1].Item2 ||
                        (answer[j].Item2 == answer[j + 1].Item2 && answer[j].Item1 > answer[j + 1].Item1))
                    {
                        var tmp = answer[j];
                        answer[j] = answer[j + 1];
                        answer[j + 1] = tmp;
                    }
                }
            }
            // end
            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;
            // code here
            string[] nm = fn(text);
            for (int i = 0; i < nm.Length; i++)
            {
                answer += cv(nm[i]);
            }
            // end
            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;
            // code here
            if (symbols == null || symbols.Length == 0)
            {
                words = new string[0][];
                return 0;
            }
            words = new string[symbols.Length][];
            int[] wc = new int[symbols.Length];
            int tw = 0;
            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null || symbols[i].Length == 0)
                {
                    words[i] = new string[0];
                    continue;
                }
                string[] pw = new string[0];
                string buf = "";
                for (int j = 0; j < symbols[i].Length; j++)
                {
                    char c = symbols[i][j];
                    if (char.IsLetter(c))
                    {
                        buf += c;
                    }
                    else
                    {
                        if (buf.Length > 0)
                        {
                            Array.Resize(ref pw, pw.Length + 1);
                            pw[pw.Length - 1] = buf;
                            buf = "";
                        }
                    }
                }
                if (buf.Length > 0)
                {
                    Array.Resize(ref pw, pw.Length + 1);
                    pw[pw.Length - 1] = buf;
                    buf = "";
                }
                words[i] = pw;
                wc[i] = pw.Length;
                tw += pw.Length;
            }
            if (tw == 0)
                return 0;
            int mx = 0;
            for (int i = 0; i < wc.Length; i++)
                if (wc[i] > mx)
                    mx = wc[i];
            int[] sc = new int[wc.Length];
            for (int i = 0; i < wc.Length; i++)
                sc[i] = wc[i];
            for (int i = 0; i < sc.Length - 1; i++)
            {
                for (int j = 0; j < sc.Length - i - 1; j++)
                {
                    if (sc[j] > sc[j + 1])
                    {
                        int tmp = sc[j];
                        sc[j] = sc[j + 1];
                        sc[j + 1] = tmp;
                    }
                }
            }
            double md;
            int n = sc.Length;
            if (n % 2 == 1)
                md = sc[n / 2];
            else
                md = (sc[n / 2 - 1] + sc[n / 2]) / 2.0;

            answer = mx - md;
            // end
            return answer;
        }
    }
}
