using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)

        private bool IsPunctuation(char c)
        {
            return char.IsPunctuation(c) && c != '-' && c != '\'';
        }

        private bool IsSeparator(char c)
        {
            return char.IsWhiteSpace(c) || IsPunctuation(c);
        }

        private bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'';
        }

        private bool IsSentenceEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }

        private bool IsVowel(char c)
        {
            return "аеёиоуыэюяaeiouy".IndexOf(char.ToLower(c)) >= 0;
        }

        private bool IsWordToken(string text, int start, int end)
        {
            bool hasLetter = false;
            for (int i = start; i <= end; i++)
            {
                if (!IsWordChar(text[i])) return false;
                if (char.IsLetter(text[i])) hasLetter = true;
            }
            return hasLetter;
        }


        private string Reverse(string text, int start, int end)
        {
            if (text == null || start < 0 || end >= text.Length || start > end) return null;
            char[] a = text.ToCharArray();
            Array.Reverse(a, start, end - start + 1);
            return new string(a);
        }


        private string AddSpaces(string input, int lineSize)
        {
            if (input == null) return null;
            string[] w = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (w.Length < 2) return input;

            int letters = 0;
            foreach (string s in w) letters += s.Length;

            int spaces = lineSize - letters;
            int gaps = w.Length - 1;
            if (spaces < gaps) return null;

            int baseCount = spaces / gaps;
            int extra = spaces % gaps;

            string result = "";
            for (int i = 0; i < w.Length; i++)
            {
                result += w[i];

                if (i < gaps)
                {
                    int count = baseCount;
                    if (i < extra) count++;

                    result += new string(' ', count);
                }
            }
            return result;
        }


        private char[] GetUnmatchedCodes(string text, int n)
        {
            if (text == null || n <= 0) return null;

            char[] buffer = new char[95];
            int count = 0;
            for (int c = 32; c <= 126 && count < n; c++)
            {
                if (text.IndexOf((char)c) < 0)
                {
                    buffer[count] = (char)c;
                    count++;
                }
            }

            char[] result = new char[count];
            for (int i = 0; i < count; i++) result[i] = buffer[i];
            return result;
        }

        private string[] GetWords(string text)
        {
            if (text == null) return null;

            int count = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (IsSeparator(text[i])) continue;
                int j = i;
                while (j + 1 < text.Length && !IsSeparator(text[j + 1])) j++;
                if (IsWordToken(text, i, j)) count++;
                i = j;
            }

            string[] words = new string[count];
            int index = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (IsSeparator(text[i])) continue;
                int j = i;
                while (j + 1 < text.Length && !IsSeparator(text[j + 1])) j++;
                if (IsWordToken(text, i, j))
                {
                    words[index] = text.Substring(i, j - i + 1);
                    index++;
                }
                i = j;
            }
            return words;
        }


        private string AppendSentence(string result, string sentence)
        {
            sentence = sentence.Trim();
            if (sentence.Length == 0) return result;
            if (result.Length > 0) result += Environment.NewLine;
            return result + sentence;
        }

        private string SentencesToLines(string text)
        {
            string result = "";
            int start = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (IsSentenceEnd(text[i]))
                {
                    while (i + 1 < text.Length && IsSentenceEnd(text[i + 1])) i++;
                    result = AppendSentence(result, text.Substring(start, i - start + 1));
                    start = i + 1;
                }
            }
            if (start < text.Length) result = AppendSentence(result, text.Substring(start));
            return result;
        }


        private bool ContainsWord(string[] array, int count, string word)
        {
            for (int i = 0; i < count; i++)
            {
                if (string.Equals(array[i], word, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            if (text == null) return null;

            answer = text;
            for (int i = 0; i < answer.Length; i++)
            {
                if (IsSeparator(answer[i])) continue;

                int j = i;
                for (; j + 1 < answer.Length && !IsSeparator(answer[j + 1]); j++) { }

                if (IsWordToken(answer, i, j))
                {
                    answer = Reverse(answer, i, j);
                }
                i = j;
            }
            answer = answer.TrimEnd();
            // end

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            if (text == null || lineSize <= 0) return null;

            string[] words = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) return null;

            string[] lines = new string[words.Length]; 
            int linesCount = 0;
            int start = 0;                
            int curLen = words[0].Length; 

            for (int i = 1; i < words.Length; i++)
            {
                if (curLen + 1 + words[i].Length <= lineSize)
                {
                    curLen += 1 + words[i].Length; 
                }
                else
                {

                    lines[linesCount] = AddSpaces(string.Join(" ", words, start, i - start), lineSize);
                    linesCount++;
                    start = i;
                    curLen = words[i].Length;
                }
            }

            lines[linesCount] = string.Join(" ", words, start, words.Length - start);
            linesCount++;

            answer = new string[linesCount];
            for (int k = 0; k < linesCount; k++) answer[k] = lines[k];
            // end

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (text == null) return null;

            if (n <= 0)
            {
                table = new (string, char)[0];
                return text.TrimEnd();
            }

            string[] pairs = new string[text.Length];
            int[] counts = new int[text.Length];
            int distinct = 0;

            for (int i = 0; i + 1 < text.Length; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string pair = text.Substring(i, 2);

                    int index = -1;
                    for (int k = 0; k < distinct; k++)
                    {
                        if (pairs[k] == pair)
                        {
                            index = k;
                            break;
                        }
                    }

                    if (index == -1)
                    {
                        pairs[distinct] = pair;
                        counts[distinct] = 1;
                        distinct++;
                    }
                    else
                    {
                        counts[index]++;
                    }
                }
            }

            for (int i = 1; i < distinct; i++)
            {
                string keyPair = pairs[i];
                int keyCount = counts[i];
                int j = i - 1;
                while (j >= 0 && counts[j] < keyCount)
                {
                    pairs[j + 1] = pairs[j];
                    counts[j + 1] = counts[j];
                    j--;
                }
                pairs[j + 1] = keyPair;
                counts[j + 1] = keyCount;
            }

            char[] codes = GetUnmatchedCodes(text, n);
            int size = Math.Min(Math.Min(n, distinct), codes.Length);

            table = new (string, char)[size];
            answer = text;

            for (int i = 0; i < size; i++)
            {
                table[i] = (pairs[i], codes[i]);
                answer = answer.Replace(pairs[i], codes[i].ToString());
            }
            answer = answer.TrimEnd();
            // end

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string[] words = GetWords(text);
            if (words == null || words.Length == 0) return null;

            int[] syllables = new int[words.Length];
            int max = 0;

            for (int i = 0; i < words.Length; i++)
            {
                int count = 0;
                foreach (char ch in words[i])
                {
                    if (IsVowel(ch)) count++;
                }
                if (count == 0) count = 1; 

                syllables[i] = count;
                if (count > max) max = count;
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
            if (symbols == null || words == null || words.Length != symbols.Length) return 0;

            texts = new string[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null)
                {
                    texts[i] = null;
                    continue;
                }

                string full = new string(symbols[i]);
                texts[i] = SentencesToLines(full);

                string[] found = GetWords(full);
                string[] old = words[i] ?? new string[0];

                string[] result = new string[old.Length + found.Length];
                int len = 0;

                for (int k = 0; k < old.Length; k++)
                {
                    if (old[k] != null)
                    {
                        result[len] = old[k];
                        len++;
                    }
                }

                for (int k = 0; k < found.Length; k++)
                {
                    string w = found[k].ToLower();

                    if (!ContainsWord(result, len, w))
                    {
                        result[len] = w;
                        len++;
                        answer++;
                    }
                }

                Array.Resize(ref result, len);
                words[i] = result;
            }
            // end

            return answer;
        }
    }
}
