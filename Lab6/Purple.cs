using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)


        #endregion
        string vowels = "аеёиоуыэюяaeiouy";
        static char[] punctuations = new char[] { ' ', '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/' };
        public char[] GetUnmatchedCodes(string text, int n)
        {
            char[] z = new char[0];
            for (int i = 32; i <= 126; i++)
            {
                char c = (char)i;
                if (z.Length < n && text.Contains(c) == false)
                {
                    Array.Resize(ref z, z.Length + 1);
                    z[z.Length - 1] = c;
                }
            }
            return z;
        }
        public string AddSpaces(string input, int lineSize)
        {

            string[] z = input.Split(' ');
            if (z.Length == 1)
            {
                return input;
            }
            int o = lineSize - input.Length;
            int i = 0;
            while (o > 0)
            {
                z[i] = z[i] + ' ';
                o--;
                i++;
                if (i == z.Length - 1)
                {
                    i = 0;
                }
            }
            return string.Join(" ", z);
        }
        public string[] GetWords(string text)
        {
            string[] ans = text.Split(punctuations, StringSplitOptions.RemoveEmptyEntries);
            ans = ans.Where(w => char.IsLetter(w[0])).ToArray();
            return ans;
        }
        public string Reverse(string text, int start, int end)
        {
            char[] z = text.ToCharArray();
            int k = 0;
            for (int i = start; i <= end; i++)
            {
                z[i] = text[end - k];
                k++;
            }
            string s = new string(z);
            return s;
        }
        
        public string Task1(string text)
        {
            string answer = null;
            
            // code here
            answer = text;
            int start = -100;
            int end = 0;
            for (int i = 0; i < text.Length; i++)
            {
                
                if (char.IsLetter(text[i]) || (text[i] == '-') || (text[i] == '\''))
                {
                    if (start == -100)
                    {
                        start = i;
                    }
                    end = i;
                }
                else
                {
                    if (start != -100)
                    {
                        if (start == 0 || !char.IsDigit(text[start - 1]))
                        {
                            answer = Reverse(answer, start, end);
                        }
                        start = -100;
                    }
                }

            
            }
            if (start != -100)
            {
                if (start == 0 || !char.IsDigit(text[start - 1]))
                {
                    answer = Reverse(answer, start, end);
                }
            }
            
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here
            string[] z = text.Split(' ');
            string s = z[0];
            int o = lineSize - z[0].Length;
            for (int i = 1; i < z.Length; i++)
            {
                if (z[i].Length + 1 <= o)
                {
                    s = s + ' ' + z[i];
                    o = o - z[i].Length - 1;
                }
                else
                {
                    s = s + '\n' + z[i];
                    o = lineSize - z[i].Length;
                }
            }
            answer = s.Split('\n');
            for (int i = 0; i < answer.Length - 1; i++)
            {
                answer[i] = AddSpaces(answer[i], lineSize);
            }
            
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            string[] z = new string[0];
            int[] m = new int[0];
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string s = text.Substring(i, 2);
                    int nom = Array.IndexOf(z, s);
                    if (nom == -1)
                    {
                        Array.Resize(ref z, z.Length + 1);
                        Array.Resize(ref m, m.Length + 1);
                        z[z.Length - 1] = s;
                        m[m.Length - 1] = 1;
                    }
                    else
                    {
                        m[nom]++;
                    }
                }
            }

            char[] c = GetUnmatchedCodes(text, n);
            int k = c.Length;
            if (z.Length < k)
            {
                k = z.Length;
            }

            answer = text;
            table = new (string, char)[k];
            for (int i = 0; i < k; i++)
            {
                int imax = 0;
                for (int j = 0; j < m.Length; j++)
                {
                    if (m[j] > m[imax])
                    {
                        imax = j;
                    }
                }
                table[i] = (z[imax], c[i]);
                answer = answer.Replace(z[imax], c[i].ToString());
                m[imax] = 0;
            }

            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;
            
            // code here
            string[] sor = GetWords(text);
            int[] k = sor.Select(w => Math.Max(1, w.Count(c => vowels.Contains(char.ToLower(c))))).ToArray();
            int mx = 0;
            for (int i = 0; i < k.Length; i++)
            {
                if (k[i] > mx)
                {
                    mx = k[i];
                }
            }
            answer = new int[mx,2];
            int z = 1;
            for (int i = 0; i < mx; i++)
            {
                answer[i, 0] = z;
                z++;
                answer[i, 1] = k.Count(x => x == i + 1);
            }
            
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;
            
            // code here
            answer = 0;
            texts = new string[symbols.Length];
            for (int i = 0; i < symbols.Length; i++)
            {
                string z = new string(symbols[i]);
                string[] w = GetWords(z.ToLower());
                for (int j = 0; j < w.Length; j++)
                {
                    if (words[i].Contains(w[j]) == false)
                    {
                        Array.Resize(ref words[i], words[i].Length + 1);
                        words[i][words[i].Length - 1] = w[j];
                        answer++;
                    }
                }
                z = z.Replace(". ", ".\r\n");
                z = z.Replace("! ", "!\r\n");
                z = z.Replace("? ", "?\r\n");
                texts[i] = z;
            }
            
            // end
            
            return answer;
        }
    }
}