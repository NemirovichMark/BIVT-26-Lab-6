using System;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)
        public string Reverse(string t, int a, int b)
        {
            string xd = "";
            foreach (char c in t[a..b]) xd = c + xd;
            return t[..a] + xd + t[b..];
        }   
        public string AddSpaces(string inputd, int line)
        {
            if (inputd.Length == 0 || line <= inputd.Length) return inputd;
            return AddSpaces(inputd.Split(' '), line);
        }
        public string AddSpaces(string[] input, int line)
        {
            if (input.Length == 1) return input[0];
            if (input.Length == 0) return "";
            int[] spaces = new int[input.Length - 1];
            int s = input.Length - 1;
            foreach (string l in input) s += l.Length;
            Array.Fill(spaces, 1);
            for (int i = 0; ; i++)
            {
                i %= spaces.Length;
                if (i == 0 || spaces[i] < spaces[0])
                {
                    spaces[i]++;
                    s++;
                    if (s == line) break;
                }
                else continue;
            }
            return MakeText(input, spaces);
        }
        public string MakeText(string[] word)
        {
            int[] wow = new int[word.Length - 1];
            Array.Fill(wow, 1);
            return MakeText(word, wow);
        }
        public string MakeText(string[] word, int[] spac)
        {
            if (word.Length == 0 || spac.Length == 0) return "";
            if (word.Length != spac.Length + 1) return string.Concat(word);
            string xd = "";
            foreach((string s, int i) in word.Zip(spac))
            {
                xd = xd + s + new string(' ', i);
            }
            return xd + word[^1];
        }
        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (n == 0 || text.Length == 0) return new char[0];
            char[] xd = new char[n];
            for (int i = 0, j = 32; i < n && j <= 126; j++)
            {
                if (!text.Contains((char)j))
                {
                    xd[i] = (char)j;
                    i++;
                }
            }
            if (xd[^1] == 0) return null;
            return xd;
        }
        public string[] GetWords(string text)
        {
            var xd = Regex.Matches(text, @"(?<!\d|\p{L})[\p{L}\-\']+(?!\d|\p{L})");
            var wow = new string[xd.Count];
            for (int i = 0; i < xd.Count; i++)
            {
                wow[i] = xd[i].Value;
            }
            return wow;
        }
        #endregion

        public string Task1(string text)
        {
            string answer = text;
            var xd = Regex.Matches(text, @"(?<!\d)[\p{L}\-\']+(?!\d)");
            for (int i = 0; i < xd.Count; i++)
            {
                answer = Reverse(answer, xd[i].Index, xd[i].Index + xd[i].Length);
            }
            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = new string[text.Length];
            string[] xd = text.Split(' ');
            int j = 0;
            int s = 0;
            while (j < xd.Length - 1)
            {
                if (xd[j + 1] == "") xd = xd.Where((valuev, idx) => idx != j + 1).ToArray();

                else if (xd[j].Length + xd[j + 1].Length + 1 <= lineSize)
                {
                    xd[j] = xd[j] + ' ' + xd[j + 1];
                    xd = xd.Where((valuev, id) => id != j + 1).ToArray();
                }
                else j++;
            }
            for (int i = 0; i < xd.Length - 1; i++)
            {
                xd[i] = AddSpaces(xd[i], lineSize);
            }
            

            return xd;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = text;
            table = new (string, char)[n];
            string[] xd = new string[text.Length];
            int[] dx = new int[text.Length];
            int j = 0;
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]) && !xd.Contains(text[i..(i + 2)]))
                {
                    xd[j] = text[i..(i + 2)];
                    dx[j] = Regex.Count(text, xd[j]);
                    j++;
                }
            }
            xd = xd[..j];
            dx = dx[..j];
            int it = 0;
            while (it < j)
            {
                if (it == 0 || dx[it] <= dx[it - 1])
                {
                    it++;
                }
                else
                {
                    (dx[it], dx[it - 1], xd[it], xd[it - 1]) = (dx[it - 1], dx[it], xd[it - 1], xd[it]);
                    it--;
                }
            }
            char[] lol = GetUnmatchedCodes(text, n);
            for (int i = 0; i < n; i++)
            {
                answer = answer.Replace(xd[i], lol[i].ToString());
                table[i] = (xd[i], lol[i]);
            }
            return answer;
        } 
        public int[,] Task4(string text)
        {
            var xd = GetWords(text);
            int[,] temp = new int[20,2];
            foreach (var x in xd)
            {
                int wow = Regex.Count(x, @"[AEIOUYaeiouyАЕЁИОУЭЮЯЫёуеыаоэяию]");
                if (wow == 0) temp[0, 1]++;
                else temp[wow - 1, 1]++;
            }
            int i;
            for (i = 20; i > 1; i--)
            {
                if (temp[i - 1, 1] != 0) break;
            }
            int[,] answer = new int[i,2];
            for (int j = 0; j < i; j++)
            {
                answer[j, 0] = j + 1;
                answer[j, 1] = temp[j, 1];
            }
            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = new string[symbols.Length];
            string[][] xd = new string[symbols.Length][];
            for (int i = 0; i < symbols.Length; i++)
            {
                texts[i] = string.Concat(symbols[i]);
                xd[i] = GetWords(texts[i].ToLower()); 
                texts[i] = Regex.Replace(texts[i], @"(?<=[.!?]) ", "\r\n");
                foreach (string s in xd[i])
                {
                    if (Regex.IsMatch(s, @"[\p{L}-']+"))
                    {
                        if (!words[i].Contains(s))
                        {
                            answer++;
                            words[i] = words[i].Append(s).ToArray();
                        }
                    }
                }
            }
            
            return answer;
        }
    }
}