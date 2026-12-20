using System;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)
        public string Reverse(string text, int start, int end)
        {
            char[] letters = text.ToCharArray();
            while (start<end)
            {
                char temp =    letters[start];
                letters[start] = letters[end];
                letters[end] = temp;
                start++;
                end--;
            }
            return new string(letters);
        }
        public bool IsPart(char symbol)
        {
            return char.IsLetterOrDigit(symbol)
                || symbol == '\''
                || symbol == '`'
                || symbol == '-';
        }
        public string encrypt(string text)
        {
            StringBuilder answer = new StringBuilder(text.Length);
            int i = 0;

            while (i<text.Length)
            {
                if (!IsPart(text[i]))
                {
                    answer.Append(text[i]);
                    i++;
                    continue;
                }

                int start = i;
                bool hasDigit  = false;

                while (i<text.Length && IsPart(text[i]))
                {
                    if (char.IsDigit(text[i]))
                        hasDigit = true;
                    i++;
                }
                
             
                string word = text.Substring(start, i-start);
                if (hasDigit) answer.Append(word);
                else
                    answer.Append(Reverse(word, 0, word.Length - 1));
                                  
            }
            return answer.ToString();

            
                  
        }
        public string AddSpaces(string input, int lineSize)
        {
            string[] words = input.Split(' ');
            if (words.Length == 1) return input;    
            
            int LengthWords = words.Sum(x => x.Length);
            int totalSpaces = lineSize - LengthWords;
            int gaps = words.Length - 1;
            int spacesPerGap = totalSpaces / gaps;
            int extraSpaces = totalSpaces % gaps;
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                result.Append(words[i]);
                if (i<gaps)
                {
                    int spaces = spacesPerGap;
                    if (i<extraSpaces)
                    {
                        spaces++;
                    }
                    result.Append(' ', spaces);
                }
            }


            return result.ToString();
        }


        public char[] GetUnmatchedCodes(string text, int n)
        {
            return Enumerable.Range(32, 95)
                .Select(number => (char)number)
                .Where(symbol => text.IndexOf(symbol) == -1)
                .Take(n)
                .ToArray();
        }
        public string[] GetWords(string text)
        {
            string[] words = new string[text.Length];
            int count = 0;
            string word = "";
            foreach (char letter in text)
            {   
                
                if (IsPart(letter)) 
                {
                    word += letter;
                }
                else if (word.Length > 0)
                {
                    words[count] = word;
                    count++;
                    word = "";
                }
            }

            if (word.Length > 0)
            {
                words[count] = word;
                count++;
            }
            return words.Take(count).Where(w => !w.Any(char.IsDigit)).ToArray();
        }
        private string FormateSentences(string article)
        {
            StringBuilder result = new StringBuilder();

            for (int i = 0;  i < article.Length; i++)
            {
                var symbol = article[i];
                result.Append(symbol);

                if (".!?".IndexOf(symbol) == -1)
                    continue;
                int next = i + 1;
                while (next<article.Length && (article[next] == ' '|| article[next] == '\t'))
                {
                    next++;
                }
                if (next > i + 1 && next < article.Length)
                {
                    result.Append(Environment.NewLine);
                    i = next - 1;
                }
            }
            return result.ToString();

        }
        private int AddMissingWords (string article, ref string[] list)
        {
            list = list ?? Array.Empty<string>();
            int added = 0;
            foreach (string word in GetWords(article))
            {
                string lower = word.ToLower();
                   
                if(Array.IndexOf(list,lower) == -1)
                {
                    Array.Resize(ref list, list.Length + 1);
                    list[list.Length-1] = lower;
                    added++;
                }    
            }
            return added;
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            answer = encrypt(text);
            
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            string[] words = text.Split(' ');
            string line = "";
            answer = new string[words.Length];
            int count = 0;
            foreach (string word in words)
            {
                int NewLength = line.Length + 1 + word.Length;
                if (line.Length == 0) line = word;
                else if (line.Length +1 +word.Length <=  lineSize)
                {
                    line += " " + word; 
                }
                else
                {
                    answer[count] = AddSpaces(line, lineSize);
                    count++;
                    line = word;
                }
               
                
            }
            if (line.Length > 0)
            {
                answer[count] = line;
                count++;
            }

            // end

            return answer.Take(count).ToArray();
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            string[] pairs = new string[text.Length];
            int count = 0;

            for (int i = 0; i + 1 < text.Length; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i+1]) )
                {
                    pairs[count] = text.Substring(i, 2);
                    count++;
                }
            }

            var groups = pairs.Take(count).GroupBy(pair => pair);

            string[] topPairs = groups
                .OrderByDescending(x => x.Count())
                .Take(n)
                .Select(x => x.Key)
                .ToArray();

            char[] codes = GetUnmatchedCodes(text, topPairs.Length);

            table = new (string, char)[codes.Length];

            answer = text;

            for (int i = 0; i<codes.Length;i++)
            {
                string pair = topPairs[i];
                char code = codes[i];
                table[i] = (pair, code);
                answer = answer.Replace(pair, code.ToString());
            }

            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string Vowels = "ёуеыаоэяииюeyuioa";
            string[] words = GetWords(text);
            int[] slogi = new int[words.Length];
            int MaxSlogov = 0;

            for (int i = 0; i < words.Length; i++)
            {
                int count = 0;
                foreach (char letter in words[i])
                {
                    if (Vowels.IndexOf(char.ToLower(letter)) >= 0)
                    {
                        count++;
                    }
                }
                slogi[i] = Math.Max(1, count);
                MaxSlogov = Math.Max(MaxSlogov, slogi[i]);
            }
            answer = new int[MaxSlogov, 2];
            for (int i = 0; i < MaxSlogov; i++)
            {
                answer[i, 0] = i + 1;
            }    
            foreach (int count in slogi)
            {
                answer[count - 1, 1]++;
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
            for (int i =0; i<symbols.Length;i++)
            {
                string article = new string(symbols[i]);
                texts[i] = FormateSentences(article);
                answer += AddMissingWords(article, ref words[i]);
            }    
            // end
            
            return answer;
        }
    }
}