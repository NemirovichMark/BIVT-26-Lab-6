using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)


        #endregion
        private string spaces(string input, int line)
        {
            string[] prob = input.Split(' ');
            if (input.Length >= line || prob.Length == 1)
            {

                return input;
            }
            int letters = 0;
            foreach (string p in prob)
            {
                letters += p.Length;
            }
            //int len = prob.Length;

            int len = prob.Length - 1;
            int spaces = line - letters;

            string result = "";
            for (int i = 0; i < prob.Length; i++)
            {
                result += prob[i];

                if (i < len)
                {
                    int cnt = spaces / len;
                    if (i < spaces % len)
                    
                        {cnt++;}
                    
                    result += new string(' ', cnt);
                }
            }
            return result;
        }
        public char[] notsimular(string text, int n)
        {
            char[] res = new char[n];
            int cnt = 0;

            for (int i = 32; i <= 126 && cnt < n; i++)
            {
                char symb = (char)i;

                if (!text.Contains(symb))
                {
                    res[cnt] = symb;
                    cnt++;
                }
            }

            char[] neww = new char[cnt];

            for (int i = 0; i < cnt; i++)
            {
                neww[i] = res[i];
            }

            return neww;
        }

            static char[] znaki = new char[] { '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/' };
            //static char[] znaki = new char[] { '.', '!', '?', ',', ':', '\"', ';', '–'};
            int cntS(string word)
            {
                string glasn = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";

                int cnt = 0;

                for (int i = 0; i < word.Length; i++)
                {
                    if (glasn.Contains(word[i]))
                    {
                        cnt++;
                    }
                }

                if (cnt == 0)
                    return 1;
                return cnt;
            }
        private bool isword(char c)
        {
            return char.IsLetterOrDigit(c) || c == '-' || c == '\'' || c == '`';
        }
        private bool IsWord(string s)
        {
            bool yep = false;
            //bool yep = true;
            foreach (char c in s)
            {
                if (char.IsDigit(c))
                {
                    return false;
                }
                if (char.IsLetter(c))
                {
                    yep = true;
                }
            }
            return yep;
        }
        private string[] GetW(string text)
        {
            string[] words = new string[0];
            int i = 0;
            while (i < text.Length)
            {
                if (isword(text[i]))
                {

                    int start = i;
                    while (i < text.Length && isword(text[i]))
                    {
                        i++;
                    }
                    string temp = text.Substring(start, i - start);

                    if (IsWord(temp))
                    {
                        Array.Resize(ref words, words.Length + 1);
                        words[words.Length - 1] = temp;
                    }
                }
                else i++;
            }
            return words;
        }

        public string Task1(string text)
        {
            string answer = null;

            char[] chars = text.ToCharArray();
            int st = 0;

            for (int i = 0; i <= chars.Length; i++)
            {
                if (i == chars.Length ||
                    znaki.Contains(chars[i]) ||
                    char.IsWhiteSpace(chars[i]))
                {
                    if (st < i)
                    {
                        bool revers = true;
                        //bool revers = false;

                        for (int j = st; j < i; j++)
                        {
                            if (!char.IsLetter(chars[j]) &&
                                chars[j] != '-' &&
                                chars[j] != '\'')
                            {
                                revers = false;
                                break;
                            }
                        }

                        if (revers)
                        {
                            Array.Reverse(chars, st, i - st);
                        }
                    }

                    st = i + 1;
                }
            }

            return new string(chars);
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            if (lineSize <= 0)
                return null;
            
            //char[]
            string[] lines = new string[0];

            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string line = "";
            foreach (string w in words)
            {
                if (line == "")
                    line = w;
                
                else if (line.Length + 1 + w.Length <= lineSize)
                  line += " " + w;
                
                else
                {
                    Array.Resize(ref lines, lines.Length + 1);
                    lines[lines.Length - 1] = line;
                    line = w;
                }
            }
            if (line != "")
            {
                Array.Resize(ref lines, lines.Length + 1);
                lines[lines.Length - 1] = line;
            }
            for (int i = 0; i < lines.Length - 1; i++)
            {
                lines[i] = spaces(lines[i], lineSize);
            }
            answer = lines;

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            string[] para = new string[text.Length];
            int[] cnt = new int[text.Length];
            int[] mesto = new int[text.Length];

            int cntpara = 0;

            for (int i = 0; i < text.Length - 1; i++)
            {
                if (!char.IsLetter(text[i]) || !char.IsLetter(text[i + 1]))
                    continue;

                string pair = text.Substring(i, 2);

                int ind = -1;

                for (int j = 0; j < cntpara; j++)
                {
                    if (para[j] == pair)
                    {
                        ind = j;
                        break;
                    }
                }

                if (ind == -1)
                {
                    para[cntpara] = pair;
                    cnt[cntpara] = 1;
                    mesto[cntpara] = i;
                    cntpara++;
                }
                else
                {
                    cnt[ind]++;
                }
            }


            int selcnt = Math.Min(n, cntpara);

            string[] selpara = new string[selcnt];
            bool[] used = new bool[cntpara];

            for (int i = 0; i < selcnt; i++)
            {
                int maxx = -1;

                for (int j = 0; j < cntpara; j++)
                {
                    if (!used[j] && (maxx == -1 || cnt[j] > cnt[maxx] || (cnt[j] == cnt[maxx] && mesto[j] < mesto[maxx])))
                        maxx = j;
                    
                }
                // para[maxx] = selpara[i];
                selpara[i] = para[maxx];
                used[maxx] = true;
            }

            char[] temp = notsimular(text, selcnt);

            table = new (string, char)[selcnt];

            for (int i = 0; i < selcnt; i++)
            {
                table[i] = (selpara[i], temp[i]);
            }


            string result = text;

            for (int i = 0; i < selcnt; i++)
            {
                result = result.Replace(
                table[i].Item1,
                table[i].Item2.ToString());
            }

            return result;


            // end

            //return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            string[] words = GetW(text);
            int maxx = 0;
            foreach (string w in words)
            {
                int s = cntS(w);
                if (s > maxx)
                {
                    maxx = s;
                }
            }

            //for (int k = 0; k < maxx; k++)
                answer = new int[maxx, 2];

            for (int k = 0; k < maxx; k++)
                            answer[k, 0] = k + 1;
            

            foreach (string w in words)
    answer[cntS(w) - 1, 1]++;
            


            // end

            return answer;
        }

        public int Task5(char[][] symb, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            //

            
            texts = new string[symb.Length];
            //
            for (int i = 0; i < symb.Length; i++)
            {
                string ar = "";
                bool flag = false;

                for (int j = 0; j < symb[i].Length; j++)
                {
                    char c = symb[i][j];
                    if (flag && c == ' ')
                    {
                        continue;
                    }


                    if (flag)
                    {
                        ar += Environment.NewLine;
                        flag = false;
                    }

                    ar += c;
                    bool vot = c == '.' &&
                        j > 0 &&
                        j < symb[i].Length - 1 &&
                        char.IsDigit(symb[i][j - 1]) &&
                        char.IsDigit(symb[i][j + 1]);

                    if ((c == '.' && !vot) || c == '!' || c == '?')
                    {
                        flag = true;
                    }
                }

                texts[i] = ar;

                string[] arW = GetW(ar);

                int prev = 0;

                string[] result = new string[(words[i] == null ? 0 : words[i].Length) + arW.Length];

                if (words[i] != null)
                {
                    for (int j = 0; j < words[i].Length; j++)
                    {
                        //тут ещ 
                        string cur = words[i][j].ToLowerInvariant();

                        if (Array.IndexOf(result, cur, 0, prev) == -1)
                        {
                            result[prev] = cur;
                            prev++;
                        }
                    }
                }

                int cnt = prev;
                for (int j = 0; j < arW.Length; j++)
                {
                    string cur = arW[j].ToLowerInvariant();

                    if (Array.IndexOf(result, cur, 0, cnt) == -1)
                    {
                        result[cnt] = cur;
                        cnt++;
                    }
                }

                answer += cnt - prev;

                words[i] = new string[cnt];

                for (int j = 0; j < cnt; j++)
                {
                    words[i][j] = result[j];
                }
            }
            //
            return answer;

            
        }
    }
}
