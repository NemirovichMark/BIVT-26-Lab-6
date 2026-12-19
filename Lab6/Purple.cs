using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)

        public string Reverse(string text, int start, int end)
        {
            if (text == null) return null;
            if (start < 0) start = 0;
            if (end >= text.Length) end = text.Length - 1;
            if (start >= end) return text;

            char[] chars = text.ToCharArray();
            Array.Reverse(chars, start, end - start + 1);
            return new string(chars);
        }

        public string AddSpaces(string input, int lineSize)
        {
            string[] words = SplitWords(input);
            if (words.Length == 0) return "";
            if (words.Length == 1) return words[0];

            int letters = 0;
            foreach (string w in words) letters += w.Length;

            int gaps = words.Length - 1;
            int spaces = Math.Max(lineSize - letters, gaps);
            int each = spaces / gaps;
            int extra = spaces % gaps;

            string result = "";
            for (int i = 0; i < words.Length; i++)
            {
                result += words[i];
                if (i < gaps) result += new string(' ', each + (i < extra ? 1 : 0));
            }
            return result;
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (n <= 0) return new char[0];

            char[] codes = new char[Math.Min(n, 95)];
            int count = 0;
            for (int c = 32; c <= 126 && count < codes.Length; c++)
            {
                if (text.IndexOf((char)c) < 0)
                {
                    codes[count] = (char)c;
                    count++;
                }
            }

            char[] result = new char[count];
            Array.Copy(codes, result, count);
            return result;
        }

        public string[] GetWords(string text)
        {
            string[] list = new string[text.Length / 2 + 1];
            int count = 0;
            int i = 0;
            while (i < text.Length)
            {
                if (IsTokenChar(text[i]))
                {
                    int j = i;
                    bool hasLetter = false;
                    bool hasDigit = false;
                    while (j < text.Length && IsTokenChar(text[j]))
                    {
                        if (IsLetter(text[j])) hasLetter = true;
                        if (IsDigit(text[j])) hasDigit = true;
                        j++;
                    }
                    if (hasLetter && !hasDigit)
                    {
                        list[count] = text.Substring(i, j - i);
                        count++;
                    }
                    i = j;
                }
                else i++;
            }

            string[] result = new string[count];
            Array.Copy(list, result, count);
            return result;
        }

        private string[] SplitWords(string text)
        {
            string[] parts = text.Split(' ');
            string[] result = new string[parts.Length];
            int count = 0;
            foreach (string part in parts)
            {
                if (part.Length > 0)
                {
                    result[count] = part;
                    count++;
                }
            }

            string[] trimmed = new string[count];
            Array.Copy(result, trimmed, count);
            return trimmed;
        }

        private bool IsLetter(char c)
        {
            string s = c.ToString();
            return s.ToUpper() != s.ToLower();
        }

        private bool IsDigit(char c)
        {
            return "0123456789".IndexOf(c) >= 0;
        }

        private bool IsTokenChar(char c)
        {
            return IsLetter(c) || IsDigit(c) || c == '-' || c == '\'';
        }

        private bool IsVowel(char c)
        {
            return "аеёиоуыэюяaeiouy".IndexOf(c.ToString().ToLower()) >= 0;
        }

        private int CountSyllables(string word)
        {
            int count = 0;
            for (int i = 0; i < word.Length; i++)
            {
                if (IsVowel(word[i])) count++;
            }
            return Math.Max(count, 1);
        }

        private bool IsSentenceEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }

        private bool IsSpace(char c)
        {
            return c == ' ' || c == '\t' || c == '\n' || c == '\r';
        }

        private string SentencesToLines(char[] symbols)
        {
            char[] buffer = new char[symbols.Length * 2 + 2];
            int count = 0;
            int i = 0;
            while (i < symbols.Length)
            {
                char c = symbols[i];
                buffer[count] = c;
                count++;
                i++;
                if (IsSentenceEnd(c))
                {
                    while (i < symbols.Length && IsSentenceEnd(symbols[i]))
                    {
                        buffer[count] = symbols[i];
                        count++;
                        i++;
                    }
                    if (i == symbols.Length || IsSpace(symbols[i]))
                    {
                        while (i < symbols.Length && IsSpace(symbols[i])) i++;
                        if (i < symbols.Length)
                        {
                            buffer[count] = '\r';
                            count++;
                            buffer[count] = '\n';
                            count++;
                        }
                    }
                }
            }
            return new string(buffer, 0, count);
        }

        private string[] MissingWords(string text, string[] existing)
        {
            string[] known = new string[existing.Length];
            for (int i = 0; i < existing.Length; i++)
            {
                known[i] = existing[i] == null ? null : existing[i].ToLower();
            }

            string[] words = GetWords(text);
            string[] fresh = new string[words.Length];
            int count = 0;
            for (int i = 0; i < words.Length; i++)
            {
                string lower = words[i].ToLower();
                if (Array.IndexOf(known, lower) < 0 && Array.IndexOf(fresh, lower, 0, count) < 0)
                {
                    fresh[count] = lower;
                    count++;
                }
            }

            string[] result = new string[count];
            Array.Copy(fresh, result, count);
            return result;
        }

        #endregion
        
        public string Task1(string text)
        {
            string answer = null;
            
            // code here

            answer = text;
            int i = 0;
            while (i < answer.Length)
            {
                if (IsTokenChar(answer[i]))
                {
                    int j = i;
                    bool hasDigit = false;
                    while (j < answer.Length && IsTokenChar(answer[j]))
                    {
                        if (IsDigit(answer[j])) hasDigit = true;
                        j++;
                    }
                    if (!hasDigit) answer = Reverse(answer, i, j - 1);
                    i = j;
                }
                else i++;
            }
            
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here

            string[] words = SplitWords(text);
            string[] lines = new string[words.Length];
            int count = 0;
            string cur = "";

            foreach (string word in words)
            {
                if (cur.Length == 0)
                {
                    cur = word;
                }
                else if (cur.Length + 1 + word.Length <= lineSize)
                {
                    cur += " " + word;
                }
                else
                {
                    lines[count] = AddSpaces(cur, lineSize);
                    count++;
                    cur = word;
                }
            }
            if (cur.Length > 0)
            {
                lines[count] = cur;
                count++;
            }

            answer = new string[count];
            Array.Copy(lines, answer, count);
            
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here

            answer = text;

            string[] pairs = new string[text.Length];
            int[] counts = new int[text.Length];
            int pairCount = 0;
            for (int i = 0; i + 1 < text.Length; i++)
            {
                if (!IsLetter(text[i]) || !IsLetter(text[i + 1])) continue;
                string pair = text.Substring(i, 2);
                int pos = Array.IndexOf(pairs, pair, 0, pairCount);
                if (pos < 0)
                {
                    pairs[pairCount] = pair;
                    counts[pairCount] = 1;
                    pairCount++;
                }
                else counts[pos]++;
            }

            char[] codes = GetUnmatchedCodes(text, n);
            n = Math.Max(0, Math.Min(n, Math.Min(pairCount, codes.Length)));

            table = new (string, char)[n];
            bool[] used = new bool[pairCount];
            for (int k = 0; k < n; k++)
            {
                int best = -1;
                for (int j = 0; j < pairCount; j++)
                {
                    if (!used[j] && (best < 0 || counts[j] > counts[best])) best = j;
                }
                used[best] = true;
                table[k] = (pairs[best], codes[k]);
                answer = answer.Replace(pairs[best], codes[k].ToString());
            }

            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;
            
            // code here

            string[] words = GetWords(text);
            int[] syllables = new int[words.Length];
            int max = 0;
            for (int i = 0; i < words.Length; i++)
            {
                syllables[i] = CountSyllables(words[i]);
                if (syllables[i] > max) max = syllables[i];
            }

            answer = new int[max, 2];
            for (int i = 0; i < max; i++) answer[i, 0] = i + 1;
            for (int i = 0; i < syllables.Length; i++) answer[syllables[i] - 1, 1]++;
            
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;
            
            // code here

            texts = new string[symbols.Length];
            string[][] result = new string[symbols.Length][];

            for (int i = 0; i < symbols.Length; i++)
            {
                char[] article = symbols[i] ?? new char[0];
                texts[i] = SentencesToLines(article);

                string[] existing = (words != null && i < words.Length && words[i] != null)
                    ? words[i]
                    : new string[0];

                string[] fresh = MissingWords(texts[i], existing);
                answer += fresh.Length;

                result[i] = new string[existing.Length + fresh.Length];
                Array.Copy(existing, result[i], existing.Length);
                Array.Copy(fresh, 0, result[i], existing.Length, fresh.Length);
            }
            words = result;
            
            // end
            
            return answer;
        }
    }
}
