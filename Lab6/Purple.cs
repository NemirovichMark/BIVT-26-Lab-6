using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)


        #endregion
        public string Reverse(string text, int start, int end)
        {
            if (start < 0 || end >= text.Length || start > end) return null;
            char[] txt = text.ToCharArray();
            Array.Reverse(txt, start, end - start + 1);
            return new string(txt);

        }
        public string Task1(string text)
        {
            string answer = null;

            // code here
            if (text == null) return null;
            if (text.Length == 0) return "";
            answer = text;
            int i = 0;
            while (i < answer.Length)
            {
                if (char.IsLetterOrDigit(answer[i]) || answer[i] == '-' || answer[i] == '\'')
                {
                    int start = i;
                    while (i < answer.Length && (char.IsLetterOrDigit(answer[i]) || answer[i] == '-' || answer[i] == '\''))
                        i++;

                    int l = start;
                    int r = i - 1;
                    while (l <= r && (answer[l] == '-' || answer[l] == '\'')) l++;
                    while (r >= l && (answer[r] == '-' || answer[r] == '\'')) r--;

                    if (l <= r)
                    {
                        bool isWord = true;
                        for (int j = l; j <= r; j++)
                        {
                            if (char.IsDigit(answer[j]))
                            {
                                isWord = false;
                                break;
                            }
                        }
                        if (isWord)
                            answer = Reverse(answer, l, r);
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

        public string AddSpaces(string input, int lineSize)
        {
            string[] txt = input.Split(' ');
            if (txt.Length == 1) return input;
            int LengthWords = txt.Sum(x => x.Length), totalSpaces = lineSize - LengthWords;
            int gaps = txt.Length - 1, spacesPerGap = totalSpaces / gaps,  extraSpaces = totalSpaces % gaps;
            StringBuilder res = new StringBuilder();
            for (int i = 0; i < txt.Length; i++)
            {
                res.Append(txt[i]);
                if (i < gaps)
                {
                    int spaces = spacesPerGap;
                    if (i < extraSpaces)
                    {
                        spaces++;
                    }
                    res.Append(' ', spaces);
                }
            }
            return res.ToString();
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here

            string[] words = text.Split(' ');
            string line = "";
            answer = new string[words.Length];
            int cnt = 0;
            foreach (string word in words)
            {
                int NewLength = line.Length + 1 + word.Length;
                if (line.Length == 0) line = word;
                else if (line.Length + 1 + word.Length <= lineSize)
                {
                    line += " " + word;
                }
                else
                {
                    answer[cnt] = AddSpaces(line, lineSize);
                    cnt++;
                    line = word;
                }
            }
            if (line.Length > 0)
            {
                answer[cnt] = line;
                cnt++;
            }
            answer = answer.Take(cnt).ToArray();
            // end

            return answer;
        }
        public char[] GetUnmatchedCodes(string text, int n)
        {
            return Enumerable.Range(32, 95)
                .Select(number => (char)number)
                .Where(symbol => text.IndexOf(symbol) == -1)
                .Take(n)
                .ToArray();
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            string[] pairs = new string[text.Length];
            int cnt = 0;
            for (int i = 0; i + 1 < text.Length; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    pairs[cnt] = text.Substring(i, 2);
                    cnt++;
                }
            }
            var groups = pairs.Take(cnt).GroupBy(pair => pair);
            string[] topPairs = groups
                .OrderByDescending(x => x.Count())
                .Take(n)
                .Select(x => x.Key)
                .ToArray();
            char[] codes = GetUnmatchedCodes(text, topPairs.Length);
            table = new (string, char)[codes.Length];
            answer = text;
            for (int i = 0; i < codes.Length; i++)
            {
                string pair = topPairs[i];
                char code = codes[i];
                table[i] = (pair, code);
                answer = answer.Replace(pair, code.ToString());
            }
            // end

            return answer;
        } 

        public string[] GetWords(string text)
        {
            return Regex.Matches(text, @"[\p{L}\d'\x60-]+")
                .Cast<Match>()
                .Select(match => match.Value)
                .Where(word => Regex.IsMatch(word, @"\A[\p{L}'\x60-]+\z")
                && Regex.IsMatch(word, @"\p{L}"))
                .ToArray();
        }
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            var a = GetWords(text);
            int[,] temp = new int[20, 2];
            foreach (var x in a)
            {
                int b = Regex.Count(x, @"[AEIOUYaeiouyАЕЁИОУЭЮЯЫёуеыаоэяию]");
                if (b == 0) temp[0, 1]++;
                else temp[b - 1, 1]++;
            }
            int i;
            for (i = 20; i > 1; i--)
                if (temp[i - 1, 1] != 0) break;
            answer = new int[i, 2];
            for (int j = 0; j < i; j++)
            {
                answer[j, 0] = j + 1;
                answer[j, 1] = temp[j, 1];
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            texts = new string[symbols.Length];
            string[][] opa = new string[symbols.Length][];

            for (int i = 0; i < symbols.Length; i++)
            {
                texts[i] = string.Concat(symbols[i]);
                opa[i] = GetWords(texts[i].ToLower());
                texts[i] = Regex.Replace(texts[i], @"(?<=[.!?]) ", "\r\n");

                foreach (string s in opa[i])
                {
                    if (Regex.IsMatch(s, @"[\p{L}-']+") && !words[i].Contains(s))
                    {
                        answer++;
                        words[i] = words[i].Append(s).ToArray();
                    }
                }
            }


            // end

            return answer;
        }
    }
}