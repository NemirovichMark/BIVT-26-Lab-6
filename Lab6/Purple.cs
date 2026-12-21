using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)

        private string Reverse(string text, int start, int end)
        {
            if (start < 0 || start > end || end >= text.Length)
                return null;

            char[] symb = text.ToCharArray();
            int len = end - start + 1;

            Array.Reverse(symb, start, len);

            return new string(symb);
        }

        private bool IsSymbol(char c)
        {
            return char.IsLetterOrDigit(c) || c == '\'' || c == '-' || c == '`';
        }

        private bool IsWord(string s)
        {
            bool letter = false;

            foreach (char symb in s)
            {
                if (char.IsDigit(symb))
                    return false;

                if (char.IsLetter(symb))
                    letter = true;
            }

            return letter;
        }

        private string[] SplitText(string input, int lineSize)
        {
            if (lineSize <= 0 || string.IsNullOrEmpty(input))
                return Array.Empty<string>();

            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] lines = new string[parts.Length];

            var line = new System.Text.StringBuilder();
            int k = 0;

            foreach (string part in parts)
            {
                if (line.Length == 0)
                {
                    line.Append(part);
                }
                else if (line.Length + part.Length + 1 <= lineSize)
                {
                    line.Append(' ').Append(part);
                }
                else
                {
                    lines[k] = line.ToString().Trim();
                    k++;

                    line.Clear();
                    line.Append(part);
                }
            }

            if (line.Length > 0)
            {
                lines[k] = line.ToString().Trim();
                k++;
            }

            Array.Resize(ref lines, k);

            return lines;
        }

        private string AddSpaces(string input, int lineSize)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (input.Length >= lineSize || parts.Length <= 1)
                return input;

            int gaps = parts.Length - 1;
            int extra = lineSize - input.Length;

            int each = extra / gaps;
            int rest = extra % gaps;

            var result = new System.Text.StringBuilder();

            for (int i = 0; i < parts.Length; i++)
            {
                result.Append(parts[i]);

                if (i < gaps)
                {
                    int amount = each + 1;

                    if (i < rest)
                        amount++;

                    result.Append(' ', amount);
                }
            }

            return result.ToString();
        }

        private char[] GetUnmatchedCodes(string text, int n)
        {
            char[] codes = new char[0];

            for (int i = 32; i <= 126 && codes.Length < n; i++)
            {
                char symb = (char)i;

                if (text.IndexOf(symb) >= 0)
                    continue;

                Array.Resize(ref codes, codes.Length + 1);
                codes[codes.Length - 1] = symb;
            }

            return codes;
        }

        private string[] GetWords(string text)
        {
            string[] result = new string[0];
            int pos = 0;

            while (pos < text.Length)
            {
                if (pos > 0 && char.IsLetterOrDigit(text[pos - 1]))
                {
                    pos++;
                    continue;
                }

                int end = pos;

                while (end < text.Length && (char.IsLetter(text[end]) || text[end] == '-' || text[end] == '\'' || text[end] == '`'))
                {
                    end++;
                }

                while (end > pos && end < text.Length && char.IsLetterOrDigit(text[end]))
                {
                    end--;
                }

                if (end == pos)
                {
                    pos++;
                    continue;
                }

                string word = text.Substring(pos, end - pos);

                if (IsWord(word))
                {
                    Array.Resize(ref result, result.Length + 1);
                    result[result.Length - 1] = word;
                }

                pos = end;
            }

            return result;
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            
            answer = text;
            int pos = 0;

            while (pos < answer.Length)
            {
                if (!IsSymbol(answer[pos]))
                {
                    pos++;
                    continue;
                }

                int first = pos;

                while (pos < answer.Length && IsSymbol(answer[pos]))
                {
                    pos++;
                }

                string word = answer.Substring(first, pos - first);

                if (IsWord(word))

                    answer = Reverse(answer, first, pos - 1);
            }
            

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            
            answer = SplitText(text, lineSize);

            for (int i = 0; i < answer.Length - 1; i++)
            {
                answer[i] = AddSpaces(answer[i], lineSize);
            }
            

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            
            if (n < 0)

                return null;

            string[] pairs = new string[0];
            int[] counts = new int[0];

            for (int i = 0; i < text.Length - 1; i++)
            {
                if (!char.IsLetter(text[i]) || !char.IsLetter(text[i + 1]))
                    continue;

                string pair = text.Substring(i, 2);
                int index = Array.IndexOf(pairs, pair);

                if (index != -1)
                {
                    counts[index]++;
                }
                else
                {
                    Array.Resize(ref pairs, pairs.Length + 1);
                    Array.Resize(ref counts, counts.Length + 1);

                    pairs[pairs.Length - 1] = pair;
                    counts[counts.Length - 1] = 1;
                }
            }

            char[] codes = GetUnmatchedCodes(text, n);
            int size = Math.Min(n, Math.Min(pairs.Length, codes.Length));

            table = new (string, char)[size];
            answer = text;

            for (int i = 0; i < size; i++)
            {
                int max = 0;

                for (int j = 1; j < pairs.Length; j++)

                {
                    if (counts[j] > counts[max])
                        max = j;
                }

                table[i] = (pairs[max], codes[i]);
                answer = answer.Replace(pairs[max], codes[i].ToString());

                counts[max] = -1;
            }
            

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            
            var list = GetWords(text);
            int[,] count = new int[20, 2];
             
            foreach (var word in list)
            {
                int vowels = 0;


                foreach (char symb in word)
                {
                    if ("AEIOUYaeiouyАЕЁИОУЭЮЯЫёуеыаоэяию".IndexOf(symb) >= 0)
                        vowels++;
                }

                if (vowels > 0)
                    count[vowels - 1, 1]++;
                else
                    count[0, 1]++;
            }

            int rows;

            for (rows = 20; rows > 1; rows--)
            {
                if (count[rows - 1, 1] != 0)
                    break;
            }

            answer = new int[rows, 2];

            for (int i = 0; i < rows; i++)
            {
                answer[i, 0] = i + 1;
                answer[i, 1] = count[i, 1];
            }
            

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            
            texts = new string[symbols.Length];
            string[][] found = new string[symbols.Length][];

            for (int i = 0; i < symbols.Length; i++)
            {
                texts[i] = string.Concat(symbols[i]);
                found[i] = GetWords(texts[i].ToLower());

                texts[i] = texts[i].Replace(". ", ".\r\n")
                                   .Replace("! ", "!\r\n")
                                   .Replace("? ", "?\r\n");

                foreach (string word in found[i])
                {
                    if (Array.IndexOf(words[i], word) >= 0)
                        continue;

                    Array.Resize(ref words[i], words[i].Length + 1);
                    words[i][words[i].Length - 1] = word;

                    answer++;
                }
            }
            

            return answer;
        }
    }
}
