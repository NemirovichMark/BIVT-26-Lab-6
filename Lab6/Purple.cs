using System;
using System.Linq;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        #region place for your methods (4+)

        public string Reverse(string text, int start, int end)
        {
            if (text == null || start < 0 || end >= text.Length || start >= end)
                return text;

            char[] ch = text.ToCharArray();
            while (start < end)
            {
                char a = ch[start];
                ch[start] = ch[end];
                ch[end] = a;
                start++;
                end--;
            }

            return new string(ch);
        }

        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            string[] bf = new string[text.Length];
            int cnt = 0;
            int i = 0;

            while (i < text.Length)
            {
                if (IsWrCh(text[i]))
                {
                    int st = i;
                    while (i < text.Length && IsWrCh(text[i]))
                        i++;

                    bool td = (st > 0 && char.IsDigit(text[st - 1]))
                        || (i < text.Length && char.IsDigit(text[i]));

                    string w = text.Substring(st, i - st);
                    if (!td && HasLt(w))
                        bf[cnt++] = w;
                }
                else
                {
                    i++;
                }
            }

            string[] res = new string[cnt];
            Array.Copy(bf, res, cnt);
            return res;
        }

        private bool HasLt(string tok)
        {
            for (int i = 0; i < tok.Length; i++)
            {
                if (char.IsLetter(tok[i]))
                    return true;
            }

            return false;
        }

        private int CountS(string w)
        {
            const string vw = "аеёиоуыэюяaeiouy";
            int cnt = 0;

            for (int i = 0; i < w.Length; i++)
            {
                if (vw.IndexOf(char.ToLower(w[i])) != -1)
                    cnt++;
            }

            return cnt == 0 ? 1 : cnt;
        }

        private string ResText(char[] s)
        {
            if (s == null || s.Length == 0)
                return string.Empty;

            string raw = new string(s);
            StringBuilder sb = new StringBuilder();
            int i = 0;

            while (i < raw.Length)
            {
                sb.Append(raw[i]);
                bool isNum = raw[i] == '.'
                    && i > 0
                    && i + 1 < raw.Length
                    && char.IsDigit(raw[i - 1])
                    && char.IsDigit(raw[i + 1]);

                if ((raw[i] == '.' || raw[i] == '!' || raw[i] == '?') && !isNum)
                {
                    int nx = i + 1;
                    while (nx < raw.Length && raw[nx] == ' ')
                        nx++;

                    if (nx < raw.Length)
                        sb.Append(Environment.NewLine);

                    i = nx;
                }
                else
                {
                    i++;
                }
            }

            return sb.ToString();
        }

        public string AddSpaces(string input, int lineSize)
        {
            if (input == null || input.Length >= lineSize)
                return input;

            string[] wr = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (wr.Length <= 1)
                return input;

            int TotalWrLnth = 0;
            for (int i = 0; i < wr.Length; i++)
                TotalWrLnth += wr[i].Length;

            int p = wr.Length - 1;
            int totalProbel = lineSize - TotalWrLnth;
            int baseProbel = totalProbel / p;
            int extraProbel = totalProbel % p;

            StringBuilder sb = new StringBuilder(lineSize);
            for (int i = 0; i < wr.Length; i++)
            {
                sb.Append(wr[i]);
                if (i < p)
                {
                    int Probelcnt = baseProbel + (i < extraProbel ? 1 : 0);
                    sb.Append(' ', Probelcnt);
                }
            }

            return sb.ToString();
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (n <= 0)
                return Array.Empty<char>();

            if (string.IsNullOrEmpty(text))
            {
                int lim = Math.Min(n, 95);
                char[] emp = new char[lim];
                for (int i = 0; i < lim; i++)
                    emp[i] = (char)(32 + i);
                return emp;
            }

            char[] bf = new char[n];
            int cnt = 0;

            for (int code = 32; code <= 126 && cnt < n; code++)
            {
                char cnd = (char)code;
                if (text.IndexOf(cnd) == -1)
                {
                    bf[cnt] = cnd;
                    cnt++;
                }
            }

            if (cnt == n)
                return bf;

            char[] res = new char[cnt];
            Array.Copy(bf, res, cnt);
            return res;
        }

        private string FindLetter(string text, (string, char)[] tBf, int actualCnt)
        {
            string bp = null;
            int bCount = 0;

            for (int i = 0; i < text.Length - 1; i++)
            {
                if (!char.IsLetter(text[i]) || !char.IsLetter(text[i + 1]))
                    continue;

                string pr = text.Substring(i, 2);
                if (tBf.Take(actualCnt).Any(x => x.Item1 == pr))
                    continue;

                int occ = CntPair(text, pr);

                if (occ > bCount)
                {
                    bCount = occ;
                    bp = pr;
                }
            }

            return bp;
        }

        private int CntPair(string text, string pr)
        {
            int cnt = 0;
            int idx = 0;

            while (idx <= text.Length - 2)
            {
                int f = text.IndexOf(pr, idx, StringComparison.Ordinal);
                if (f == -1)
                    break;

                cnt++;
                idx = f + 2;
            }

            return cnt;
        }

        private bool IsWrCh(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'';
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            if (string.IsNullOrEmpty(text))
                return text;

            string cur = text;
            int i = 0;

            while (i < cur.Length)
            {
                if (IsWrCh(cur[i]))
                {
                    int st = i;
                    while (i < cur.Length && IsWrCh(cur[i]))
                        i++;

                    bool td = (st > 0 && char.IsDigit(cur[st - 1]))
                        || (i < cur.Length && char.IsDigit(cur[i]));

                    if (!td)
                        cur = Reverse(cur, st, i - 1);
                }
                else
                {
                    i++;
                }
            }

            answer = cur;
            // end

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            if (string.IsNullOrEmpty(text) || lineSize <= 0)
                return Array.Empty<string>();

            string[] wr = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (wr.Length == 0)
                return Array.Empty<string>();

            string[] linesB = new string[wr.Length];
            int linesCnt = 0;

            StringBuilder currentL = new StringBuilder();
            for (int i = 0; i < wr.Length; i++)
            {
                string w = wr[i];
                if (currentL.Length == 0)
                {
                    currentL.Append(w);
                }
                else if (currentL.Length + 1 + w.Length <= lineSize)
                {
                    currentL.Append(' ');
                    currentL.Append(w);
                }
                else
                {
                    linesB[linesCnt++] = AddSpaces(currentL.ToString(), lineSize);
                    currentL.Clear();
                    currentL.Append(w);
                }
            }

            if (currentL.Length > 0)
                linesB[linesCnt++] = currentL.ToString();

            answer = new string[linesCnt];
            Array.Copy(linesB, answer, linesCnt);
            // end

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (string.IsNullOrEmpty(text) || n <= 0 || text.Length < 2)
            {
                table = Array.Empty<(string, char)>();
                return text;
            }

            char[] cds = GetUnmatchedCodes(text, n);
            (string, char)[] tBf = new (string, char)[cds.Length];
            int actualCnt = 0;
            string comp = text;

            for (int step = 0; step < cds.Length; step++)
            {
                string bestP = FindLetter(text, tBf, actualCnt);
                if (bestP == null)
                    break;

                char codeC = cds[step];
                comp = comp.Replace(bestP, codeC.ToString(), StringComparison.Ordinal);
                tBf[actualCnt++] = (bestP, codeC);
            }

            table = new (string, char)[actualCnt];
            Array.Copy(tBf, table, actualCnt);
            answer = comp;
            // end

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string[] wr = GetWords(text);
            if (wr.Length == 0)
                return new int[0, 2];

            int[] syl = new int[wr.Length];
            int maxS = 0;

            for (int i = 0; i < wr.Length; i++)
            {
                int sc = CountS(wr[i]);
                syl[i] = sc;
                if (sc > maxS)
                    maxS = sc;
            }

            answer = new int[maxS, 2];
            for (int s = 1; s <= maxS; s++)
                answer[s - 1, 0] = s;

            for (int i = 0; i < syl.Length; i++)
                answer[syl[i] - 1, 1]++;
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
                texts = Array.Empty<string>();
                return 0;
            }

            texts = new string[symbols.Length];
            if (words == null)
                words = new string[symbols.Length][];

            for (int i = 0; i < symbols.Length; i++)
            {
                texts[i] = ResText(symbols[i]);

                string[] ex = words[i] ?? Array.Empty<string>();
                string[] ext = GetWords(texts[i]);

                string[] nEx = ex
                    .Where(w => !string.IsNullOrEmpty(w))
                    .Select(w => w.ToLower())
                    .Distinct()
                    .ToArray();

                string[] nExt = ext
                    .Select(w => w.ToLower())
                    .Distinct()
                    .ToArray();

                string[] cmb = nEx
                    .Union(nExt)
                    .ToArray();

                answer += cmb.Length - nEx.Length;
                words[i] = cmb;
            }
            // end

            return answer;
        }
    }
}
