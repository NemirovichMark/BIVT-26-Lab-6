using System;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        public string Reverse(string text, int start, int end)
        {
            if (text == null)
                return null;
            
            if (start < 0 || end >= text.Length || start > end)
                return null;
            
            char[] a = text.ToCharArray();
            int i = start;
            int j = end;
            
            while (i < j)
            {
                char t = a[i];
                a[i] = a[j];
                a[j] = t;
                i++;
                j--;
            }
            return new string(a);
        }

        public string AddSpaces(string input, int lineSize)
        {
            if (input == null || lineSize <= 0)
                return null;
            
            string t = input.Trim();
            
            if (t.Length == 0)
                return null;
            
            string[] w = t.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (w.Length <= 1)
                return t;
            
            int sum = 0;
            
            for (int i = 0; i < w.Length; i++)
                sum += w[i].Length;
            int gaps = w.Length - 1;
            int add = lineSize - sum - gaps;
            
            if (add < 0)
                return null;
            
            if (add == 0)
                return t;
            
            int b = add / gaps;
            int r = add % gaps;
            string res = "";
            
            for (int i = 0; i < w.Length; i++)
            {
                res += w[i];
                if (i < gaps)
                {
                    int cnt = 1 + b + (i < r ? 1 : 0);
                    for (int k = 0; k < cnt; k++)
                        res += ' ';
                }
            }
            return res;
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (text == null || n < 0)
                return null;
            
            if (n == 0)
                return new char[0];
            
            if (n > 95)
                return null;
            
            bool[] used = new bool[127];
           
            for (int i = 0; i < text.Length; i++)
            {
                int v = (int)text[i];
                if (v >= 32 && v <= 126)
                    used[v] = true;
            }
            char[] res = new char[n];
            int k = 0;
            
            for (int c = 32; c <= 126 && k < n; c++)
            {
                if (!used[c])
                {
                    res[k] = (char)c;
                    k++;
                }
            }
            
            if (k < n)
                return null;
            return res;
        }

        public string[] GetWords(string text)
        {
            if (text == null)
                return null;
           
            string[] res = new string[0];
            int n = text.Length;
            int i = 0;
            
            while (i < n)
            {
                char c = text[i];
                if (char.IsLetter(c) || char.IsDigit(c) || c == '-' || c == '\'')
                {
                    int st = i;
                    bool hd = false;
                    bool hl = false;
                    while (i < n)
                    {
                        char d = text[i];
                        if (char.IsLetter(d))
                            hl = true;
                        else if (char.IsDigit(d))
                            hd = true;
                        else if (d != '-' && d != '\'')
                            break;
                        i++;
                    }
                    if (hl && !hd)
                    {
                        string tok = text.Substring(st, i - st).Trim('-', '\'');
                        if (tok.Length > 0)
                        {
                            Array.Resize(ref res, res.Length + 1);
                            res[res.Length - 1] = tok;
                        }
                    }
                }
                else
                    i++;
            }
            return res;
        }

        private string MkTxt(char[] s)
        {
            if (s == null || s.Length == 0)
                return "";
            
            StringBuilder sb = new StringBuilder();
            string cur = "";
            
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                
                if (c == '\r' || c == '\n' || c == '\t')
                    c = ' ';
                
                if (c == ' ' && cur.Length > 0 && cur[cur.Length - 1] == ' ')
                    continue;
                
                cur += c;
                bool end = (c == '!' || c == '?');
                
                if (c == '.')
                {
                    if (i > 0 && i + 1 < s.Length &&
                        s[i - 1] >= '0' && s[i - 1] <= '9' &&
                        s[i + 1] >= '0' && s[i + 1] <= '9')
                        end = false;
                    else
                        end = true;
                }
                if (end)
                {
                    while (i + 1 < s.Length)
                    {
                        char nx = s[i + 1];
                        if (nx == '"' || nx == '\'' || nx == ')' || nx == ']' || nx == '}' || nx == '.' || nx == '!' || nx == '?')
                        {
                            i++;
                            cur += s[i];
                        }
                        else
                            break;
                    }
                    cur = cur.Trim();
                    if (cur != "")
                    {
                        if (sb.Length > 0)
                            sb.AppendLine();
                        sb.Append(cur);
                    }
                    cur = "";
                }
            }
            cur = cur.Trim();
            
            if (cur != "")
            {
                if (sb.Length > 0)
                    sb.AppendLine();
                sb.Append(cur);
            }
            return sb.ToString();
        }

        private int AddW(ref string[] ex, string[] w)
        {
            string[] cur = new string[0];
            
            if (ex != null)
            {
                for (int i = 0; i < ex.Length; i++)
                {
                    if (ex[i] == null)
                        continue;
                    string lw = ex[i].ToLower().Trim('-', '\'');
                    
                    if (lw.Length == 0)
                        continue;
                    bool f = false;
                    
                    for (int j = 0; j < cur.Length; j++)
                    {
                        if (cur[j] == lw)
                        {
                            f = true;
                            break;
                        }
                    }
                    if (!f)
                    {
                        Array.Resize(ref cur, cur.Length + 1);
                        cur[cur.Length - 1] = lw;
                    }
                }
            }
            int add = 0;
            if (w != null)
            {
                for (int i = 0; i < w.Length; i++)
                {
                    if (w[i] == null)
                        continue;
                    
                    string lw = w[i].ToLower().Trim('-', '\'');
                    
                    if (lw.Length == 0)
                        continue;
                    
                    bool f = false;
                    
                    for (int j = 0; j < cur.Length; j++)
                    {
                        if (cur[j] == lw)
                        {
                            f = true;
                            break;
                        }
                    }
                    if (!f)
                    {
                        Array.Resize(ref cur, cur.Length + 1);
                        cur[cur.Length - 1] = lw;
                        add++;
                    }
                }
            }
            ex = cur;
            return add;
        }

        public string Task1(string text)
        {
            string answer = null;

            if (text == null)
                return null;
            
            answer = "";
            int n = text.Length;
            int i = 0;
            
            while (i < n)
            {
                char c = text[i];
                if (char.IsLetter(c) || char.IsDigit(c) || c == '-' || c == '\'')
                {
                    int st = i;
                    bool hd = false;
                    bool hl = false;
                    while (i < n)
                    {
                        char d = text[i];
                        if (char.IsLetter(d))
                            hl = true;
                        else if (char.IsDigit(d))
                            hd = true;
                        else if (d != '-' && d != '\'')
                            break;
                        i++;
                    }
                    string tok = text.Substring(st, i - st);
                    if (hl && !hd)
                        answer += Reverse(tok, 0, tok.Length - 1);
                    else
                        answer += tok;
                }
                else
                {
                    answer += c;
                    i++;
                }
            }
            answer = answer.TrimEnd(' ', '\n', '\r', '\t');

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            if (text == null || lineSize <= 0)
                return null;
            
            string t = text.Trim();
            
            if (t.Length == 0)
                return null;
            
            string[] w = t.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (w.Length == 0)
                return null;
            
            for (int i = 0; i < w.Length; i++)
            {
                if (w[i].Length > lineSize)
                    return null;
            }
            string[] lines = new string[0];
            string cur = "";
            
            for (int i = 0; i < w.Length; i++)
            {
                if (cur == "")
                    cur = w[i];
                else if (cur.Length + 1 + w[i].Length <= lineSize)
                    cur += " " + w[i];
                else
                {
                    Array.Resize(ref lines, lines.Length + 1);
                    lines[lines.Length - 1] = AddSpaces(cur, lineSize);
                    cur = w[i];
                }
            }
            if (cur != "")
            {
                Array.Resize(ref lines, lines.Length + 1);
                lines[lines.Length - 1] = cur;
            }
            answer = lines;

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            if (text == null)
            {
                table = null;
                return null;
            }
            
            if (n < 0)
            {
                table = null;
                return null;
            }
            
            if (n == 0)
            {
                table = new (string, char)[0];
                return text;
            }
            
            string[] ps = new string[0];
            int[] cs = new int[0];
            
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string p = "" + text[i] + text[i + 1];
                    int idx = -1;
                    for (int j = 0; j < ps.Length; j++)
                    {
                        if (ps[j] == p)
                        {
                            idx = j;
                            break;
                        }
                    }
                    if (idx == -1)
                    {
                        Array.Resize(ref ps, ps.Length + 1);
                        Array.Resize(ref cs, cs.Length + 1);
                        ps[ps.Length - 1] = p;
                        cs[cs.Length - 1] = 1;
                    }
                    else
                        cs[idx]++;
                }
            }
            int len = ps.Length;
            
            if (len == 0)
            {
                table = new (string, char)[0];
                return text;
            }
            
            for (int i = 0; i < len - 1; i++)
            {
                for (int j = 0; j < len - 1 - i; j++)
                {
                    if (cs[j] < cs[j + 1])
                    {
                        string tp = ps[j];
                        ps[j] = ps[j + 1];
                        ps[j + 1] = tp;
                        int tc = cs[j];
                        cs[j] = cs[j + 1];
                        cs[j + 1] = tc;
                    }
                }
            }
            int take = Math.Min(n, len);
            char[] codes = GetUnmatchedCodes(text, take);
            
            if (codes == null)
            {
                table = null;
                return null;
            }
            
            table = new (string, char)[take];
            
            for (int i = 0; i < take; i++)
                table[i] = (ps[i], codes[i]);
            answer = text;
            
            for (int k = 0; k < take; k++)
                answer = answer.Replace(table[k].Item1, table[k].Item2.ToString());

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            if (text == null)
                return null;
            
            string[] w = GetWords(text);
            
            if (w == null || w.Length == 0)
                return null;
            
            string v = "аеёиоуыэюяaeiouy";
            int mx = 0;
            int[] scs = new int[w.Length];
            
            for (int i = 0; i < w.Length; i++)
            {
                int sc = 0;
                string lw = w[i].ToLower();
                for (int j = 0; j < lw.Length; j++)
                {
                    if (v.IndexOf(lw[j]) >= 0)
                        sc++;
                }
                if (sc == 0)
                    sc = 1;
                scs[i] = sc;
                if (sc > mx)
                    mx = sc;
            }
            answer = new int[mx, 2];
            
            for (int i = 0; i < mx; i++)
            {
                answer[i, 0] = i + 1;
                answer[i, 1] = 0;
            }
            
            for (int i = 0; i < w.Length; i++)
                answer[scs[i] - 1, 1]++;

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            if (symbols == null)
            {
                texts = null;
                return 0;
            }
            
            int len = symbols.Length;
            texts = new string[len];
            
            if (words == null)
                words = new string[len][];
            
            else if (words.Length != len)
                Array.Resize(ref words, len);
            
            for (int i = 0; i < len; i++)
            {
                texts[i] = MkTxt(symbols[i]);
                string[] w = GetWords(texts[i]);
                if (words[i] == null)
                    words[i] = new string[0];
                answer += AddW(ref words[i], w);
            }

            return answer;
        }
    }
}

