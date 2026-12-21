using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Tracing;
using System.Security;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        static string Reverse(string text, int start, int end)
        {
            char[] textch= text.ToCharArray();
            while (start<end)
            {
                char b = textch[start];
                textch[start] = textch[end];
                textch[end] = b;
                start++;
                end--;
            }
            string bb = string.Join("", textch);
            return bb;
        }

        static string AddSpaces(string input, int lineSize)
        {
            string[] words = input.Split(' ');
            if (words.Length == 1)
                return input;
            int a = (lineSize - input.Length) / (words.Length - 1);
            int b = (lineSize - input.Length) % (words.Length - 1);
            string result = words[0];
            for (int i=1; i<words.Length; i++)
            {
                for (int j = 0; j <= a; j++)
                    result = result + " ";
                if (i <= b)
                    result = result + " ";
                result = result + words[i];
            }
            return result;
        }
        char[] GetUnmatchedCodes(string text, int n)
        {
            char[] codes= new char[n];
            int k = 0; ;
            for (int i=32; i<=126 && k<n; i++)
            {
                if (text.IndexOf((char)i) == -1)
                {
                    codes[k] = (char)i;
                    k++;
                }
            }
            char[] result = new char[k];
            for (int i=0; i<result.Length; i++)
            {
                result[i] = codes[i];
            }
            return result;
        }

        string[] GetWords(string text)
        {
            char[] tt=text.ToCharArray();

            for (int i=0; i<tt.Length; i++)
            {
                if (char.IsLetterOrDigit(tt[i]) == false && tt[i]!='-' && tt[i]!='\'')
                {
                    tt[i] = ' ';
                }
            }
            text = string.Join("", tt);
            string[] ttx = text.Split(" ");
            ttx = ttx.Where(x => x.Any(c => char.IsLetter(c))
                      && !x.Any(c => char.IsDigit(c))).ToArray();
            return ttx;
        }

        public string Task1(string text)
        {
            string answer = null;
            int start = 0;
            int end = 0;
            bool digit= false; 
            for (int i=0; i<text.Length; i++)
            {
                if (char.IsDigit(text[i])==true)
                {
                    digit = true;
                }
                if (char.IsLetterOrDigit(text[i])==false && text[i]!='-' && text[i]!='\'')
                {
                    if (digit == false)
                    {
                        end = i - 1;
                        text = Reverse(text, start, end);
                    }
                    start = i + 1;
                    digit = false;
                }
            }
            if (digit==false)
                text= Reverse(text, start, text.Length-1);
            answer = text;
            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;
            string[] words = text.Split(' ');
            answer= new string[words.Length];
            answer[0]=words[0];
            int k = 0;
            for (int i=1; i<words.Length; i++)
            {
                if (answer[k].Length + words[i].Length + 1 <= lineSize)
                    answer[k] = answer[k] + " " + words[i];
                else
                {
                    answer[k] = AddSpaces(answer[k], lineSize);
                    k = k + 1;
                    answer[k]=words[i];
                }
            }

            string[] result = new string[k + 1];
            for (int i=0; i<=k; i++)
                result[i] = answer[i];
            return result;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;
            int[] count = new int[text.Length];
            int k = 0;
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string par = "" + text[i] + text[i + 1];
                    int j = text.IndexOf(par);
                    if (count[j] == 0)
                        k++;
                    count[j]++;
                }
            }
            if (n > k)
                n = k;
            char[] codes = GetUnmatchedCodes(text, n);
            table = new (string, char)[codes.Length];
            string result = text;
            for (int i = 0; i < codes.Length; i++)
            {
                int max = 0;
                for (int j = 1; j < count.Length; j++)
                {
                    if (count[j] > count[max])
                        max = j;
                }
                string par = "" + text[max] + text[max + 1];
                table[i] = (par, codes[i]);
                result = result.Replace(par, "" + codes[i]);
                count[max] = 0;
            }
            answer = result;

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;
            string[] words = GetWords(text);
            string volwes = "уеыаоэяиюёЁУЕЫАОЭЯИЮeyuioaEYUIOA";
            int[] count = new int[text.Length + 1];
            int k = 0;
            int max = 0;
            for (int i=0; i<words.Length; i++)
            {
                k = 0;
                for (int j=0; j < words[i].Length; j++)
                {
                    if (volwes.IndexOf(words[i][j]) != -1)
                        k++;
                }

                if (k == 0)
                    k = 1;
                count[k]++;
                if (k > max)
                    max = k;
            }
            answer = new int[max, 2];
            for (int i = 0; i < max; i++)
            {
                answer[i, 0] = i + 1;
                answer[i, 1] = count[i + 1];
            }
            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;
            texts = new string[symbols.Length];
            for (int i=0; i<symbols.Length; i++)
            {
                string text = string.Join("", symbols[i]);
                texts[i] = text.Replace(". ", "." + Environment.NewLine);
                texts[i] = texts[i].Replace("! ", "!" + Environment.NewLine);
                texts[i] = texts[i].Replace("? ", "?" + Environment.NewLine);
                string[] tt = GetWords(text.ToLower());
                for (int j=0; j<tt.Length; j++)
                {
                    if (words[i].Contains(tt[j]) == false)
                    {
                        words[i] = words[i].Append(tt[j]).ToArray();
                        answer++;
                    }
                }
            }
            return answer;
        }
    }
}
