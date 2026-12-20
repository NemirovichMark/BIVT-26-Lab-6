using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)
        private bool IsWordChar(char c)
        {
            return char.IsLetterOrDigit(c) || c == '-' || c == '\'' || c == '`';
        }
        private bool IsWord(string s)
        {
            bool hasLetter = false;
            foreach (char c in s)
            {
                if (char.IsDigit(c))
                {
                    return false;
                }
                if (char.IsLetter(c))
                {
                    hasLetter = true;
                }
            }
            return hasLetter;
        }
        private string[] GetWords(string text)
        {
            string[] words = new string[0];
            int i = 0;
            while (i < text.Length)
            {
                if (IsWordChar(text[i]))
                {
                    int start = i;
                    while (i < text.Length && IsWordChar(text[i]))
                    {
                        i++;
                    }
                    string token = text.Substring(start, i - start);
                    if (IsWord(token))
                    {
                        Array.Resize(ref words, words.Length + 1);
                        words[words.Length - 1] = token;
                    }
                }
                else i++;
            }
            return words;
        }
        private string Reverse(string text, int start, int end)
        {
            if (start < 0 || end >= text.Length || start > end)
            {
                return null;
            }
            char[] chars = text.ToCharArray();
            Array.Reverse(chars, start, end - start + 1);
            return new string(chars);
        }
        private string AddSpaces(string input, int lineSize)
        {
            string[] parts = input.Split(' ');
            if (parts.Length == 1 || input.Length >= lineSize)
            {
                return input;
            }
            int letters = 0;
            foreach (string p in parts)
            {
                letters += p.Length;
            }
            int gaps = parts.Length - 1;
            int spaces = lineSize - letters;
            string result = "";
            for (int i = 0; i < parts.Length; i++)
            {
                result += parts[i];
                if (i < gaps)
                {
                    int count = spaces / gaps;
                    if (i < spaces % gaps)
                    {
                        count++;
                    }
                    result += new string(' ', count);
                }
            }
            return result;
        }
        private char[] GetUnmatchedCodes(string text, int n)
        {
            char[] codes = new char[0];
            for (int c = 32; c <= 126 && codes.Length < n; c++)
            {
                if (text.IndexOf((char)c) < 0)
                {
                    Array.Resize(ref codes, codes.Length + 1);
                    codes[codes.Length - 1] = (char)c;
                }
            }
            return codes;
        }
        private int SlogCount(string word)
        {
            int count = 0;
            foreach (char c in word)
            {
                if ("аеёиоуыэюяaeiouy".IndexOf(char.ToLower(c)) >= 0)
                {
                    count++;
                }
            }
            if (count == 0) count = 1;
            return count;
        }

        private bool IsEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }
        private string[] GetSentences(string text)
        {
            string[] sentences = new string[0];
            string current = "";
            for (int i = 0; i < text.Length; i++)
            {
                current += text[i];
                if (IsSentenceEnd(text, i) && (i == text.Length - 1 || !IsEnd(text[i + 1])))
                {
                    current = current.Trim();
                    if (current != "")
                    {
                        Array.Resize(ref sentences, sentences.Length + 1);
                        sentences[sentences.Length - 1] = current;
                    }
                    current = "";
                }
            }
            current = current.Trim();
            if (current != "")
            {
                Array.Resize(ref sentences, sentences.Length + 1);
                sentences[sentences.Length - 1] = current;
            }
            return sentences;
        }
        private bool IsSentenceEnd(string text, int i)
        {
            if (!IsEnd(text[i]))
            {
                return false;
            }
            if (text[i] == '.' && i > 0 && i + 1 < text.Length && char.IsDigit(text[i - 1]) && char.IsDigit(text[i + 1]))
            {
                return false;
            }
            return true;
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
                if (IsWordChar(answer[i]))
                {
                    int begin = i;
                    while (i < answer.Length && IsWordChar(answer[i]))
                    {
                        i++;
                    }
                    if (IsWord(answer.Substring(begin, i - begin)))
                    {
                        answer = Reverse(answer, begin, i - 1);
                    }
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
            if (lineSize <= 0)
            {
                return null;
            }
            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string[] lines = new string[0];
            string line = "";
            foreach (string x in words)
            {
                if (line == "")
                {
                    line = x;
                }
                else if (line.Length + 1 + x.Length <= lineSize)
                {
                    line += " " + x;
                }
                else
                {
                    Array.Resize(ref lines, lines.Length + 1);
                    lines[lines.Length - 1] = line;
                    line = x;
                }
            }
            if (line != "")
            {
                Array.Resize(ref lines, lines.Length + 1);
                lines[lines.Length - 1] = line;
            }
            for (int i = 0; i < lines.Length - 1; i++)
            {
                lines[i] = AddSpaces(lines[i], lineSize);
            }
            answer = lines;
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (n < 0)
            {
                return null;
            }
            string[] pairs = new string[0];
            int[] counts = new int[0];
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string pair = text.Substring(i, 2);
                    int position = Array.IndexOf(pairs, pair);
                    if (position == -1)
                    {
                        Array.Resize(ref pairs, pairs.Length + 1);
                        Array.Resize(ref counts, counts.Length + 1);
                        pairs[pairs.Length - 1] = pair;
                        counts[counts.Length - 1] = 1;
                    }
                    else
                    {
                        counts[position]++;
                    }
                }
            }
            char[] codes = GetUnmatchedCodes(text, n);
            int size = Math.Min(n, Math.Min(pairs.Length, codes.Length));
            table = new (string, char)[size];
            answer = text;
            for (int k = 0; k < size; k++)
            {
                int best = 0;
                for (int j = 1; j < pairs.Length; j++)
                {
                    if (counts[j] > counts[best])
                    {
                        best = j;
                    }
                }
                table[k] = (pairs[best], codes[k]);
                answer = answer.Replace(pairs[best], codes[k].ToString());
                counts[best] = -1;
            }
            // end

            return answer;
        }
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string[] words = GetWords(text);
            int max = 0;
            foreach (string w in words)
            {
                int s = SlogCount(w);
                if (s > max)
                {
                    max = s;
                }
            }

            answer = new int[max, 2];
            for (int k = 0; k < max; k++)
            {
                answer[k, 0] = k + 1;
            }

            foreach (string w in words)
            {
                answer[SlogCount(w) - 1, 1]++;
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            if (symbols.Length != words.Length)
            {
                return 0;
            }
            texts = new string[symbols.Length];
            for (int i = 0; i < symbols.Length; i++)
            {
                string article = new string(symbols[i]);
                texts[i] = string.Join(Environment.NewLine, GetSentences(article));
                string[] list = words[i];
                foreach (string w in GetWords(article))
                {
                    string lower = w.ToLower();
                    if (Array.IndexOf(list, lower) == -1)
                    {
                        Array.Resize(ref list, list.Length + 1);
                        list[list.Length - 1] = lower;
                        answer++;
                    }
                }
                words[i] = list;
            }
            // end

            return answer;
        }
    }
}
