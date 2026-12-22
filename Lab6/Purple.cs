using System;

namespace Lab6
{
    public class Purple
    {
        public static string Reverse(string text, int start, int end)
        {
            char[] bkv = text.ToCharArray();
            while (start < end)
            {
                char temp = bkv[start];
                bkv[start] = bkv[end];
                bkv[end] = temp;
                start++; end--;
            }
            return new string(bkv);
        }

         public static string AddSpaces(string input, int lineSize)
         {
            if (input.Length >= lineSize) { return input; }

            string[] words = input.Split(' ');
            int n = words.Length;
            if (n <= 1) { return input; }

            int klet = words.Sum(x => x.Length);
            int ksp = lineSize - klet;
            int gaps = n - 1;

            int spingap = ksp / gaps;
            int ex = ksp % gaps;

            string ans = "";
            for (int i = 0; i < n; i++)
            {
                ans += words[i];
                if (i < gaps)
                {
                    int add = spingap;
                    if (i < ex) { add++; }
                    ans += new string(' ', add);
                }
            }
            return ans;
         }

        public static char[] GetUnmatchCodes(string text, int n)
        {
            char[] ans = new char[n];
            int found = 0;

            for (int i = 32; i <= 126 && found < n; i++)
            {
                char a = (char)i;
                if (!text.Contains(a))
                {
                    ans[found] = a;
                    found++;
                }
            }

            return ans;
        }

        public static string[] GetWords(string text)
        {
            char[] zn = {',', '.', '!', '?', ':', ';', '\"', '(', ')', '[', ']', '{', '}', '/', '–'};
            string[] words = text.Split(' ')
                .Select(x => x.Trim(zn))
                .Where(x => x!="")
                .Where(x => x.All(y=> char.IsLetter(y) || y == '-' || y == '\''))
                .ToArray();
            return words;
        }

        public string Task1(string text)
        {
            string answer = null;
            
            // code here
            for (int i = 0; i < text.Length;)
            {
                
                if (char.IsDigit(text[i]))
                {
                    while (i < text.Length && char.IsLetterOrDigit(text[i])) { i++; }
                    continue;
                }

                if (!char.IsLetter(text[i])) { i++; continue; }

                int start = i;
                while (i < text.Length && (char.IsLetter(text[i]) || ((text[i] == '-' || text[i] == '\'') && char.IsLetter(text[i+1]))))
                {
                    i++;
                }
                int end = i - 1;
                text = Reverse(text, start, end);
            }
            answer = text;
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here

            if (lineSize <= 0) return new string[0];

            string[] words = text.Split(' ');
                
            int linec = 1;
            int len = words[0].Length;
            for (int i = 1; i < words.Length; i++)
            {
                if (len +1 + words[i].Length <= lineSize)
                {
                    len += 1 + words[i].Length;
                }
                else
                {
                    linec++;
                    len = words[i].Length;
                }
            }
            answer = new string[linec];
            int lid = 0;
            int start = 0;
            len = words[0].Length;
            for (int i = 1; i < words.Length; i++)
            {
                if (len + 1 + words[i].Length <= lineSize)
                {
                    len += 1 + words[i].Length;
                }
                else
                {
                    string raw = string.Join(" ", words, start, i - start);
                    answer[lid] = AddSpaces(raw, lineSize);
                    lid++;
                    start = i;
                    len = words[i].Length;
                }
            }
            string lastRaw = string.Join(" ", words, start, words.Length - start);
            answer[lid] = lastRaw;

            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (n <= 0)
            {
                table = [];
                return text;
            }

            char[] shi = GetUnmatchCodes(text, n);

            string[] pairs = Enumerable.Range(0, Math.Max(0, text.Length - 1))
                .Select(x => new { pr = text.Substring(x, 2), ind = x })
                .Where(x => char.IsLetter(x.pr[0]) && char.IsLetter(x.pr[1]))
                .GroupBy(x => x.pr)
                .OrderByDescending(x => x.Count())
                .ThenBy(x => x.Min(x => x.ind))
                .Take(n)
                .Select(x => x.Key)
                .ToArray();

            int k = Math.Min(pairs.Length, shi.Length);
            table = new (string, char)[k];

            for (int i = 0; i < k; i++)
            {
                table[i] = (pairs[i], shi[i]);
                text = text.Replace(pairs[i], shi[i].ToString());
            }
            answer = text;
            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            int[] vowelsAmount(string[] words)
            {
                int[] ans = new int[words.Length];
                char[] vowels = { 'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я', 'a', 'e', 'i', 'o', 'u', 'y' };

                ans = words.Select(x =>
                {
                    int k = x.Count(y => vowels.Contains(y));
                    if (k == 0) { return 1; }
                    else { return k; }
                }).ToArray();
                
                return ans;
            }
            string[] words = GetWords(text);
            words = words.Select(x => x.ToLower()).ToArray();
            int[] vowk = vowelsAmount(words);
            int maxVow = vowk.Max();

            answer = new int[maxVow, 2];

            for (int i = 0; i < maxVow; i++)
            {
                answer[i, 0] = i + 1;
                answer[i,1] = vowk.Count(x => x == i + 1);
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
            for (int i = 0; i < symbols.Length; i++)
            {
                string raw = new string(symbols[i]);

                texts[i] = raw.Replace(". ", ".\r\n")
                    .Replace("? ", "?\r\n")
                    .Replace("! ", "!\r\n");

                string[] allwords = GetWords(raw)
                    .Select(x => x.ToLower())
                    .Distinct()
                    .ToArray();

                string[] ourw = words[i].Select(x => x.ToLower())
                    .Distinct()
                    .ToArray();
                string[] missing = allwords.Except(ourw).ToArray();

                answer += missing.Length;
                words[i] = ourw.Concat(missing).ToArray();
            }
            
            
            // end
            
            return answer;
        }
    }
}
