using System;
using System.Collections.Generic;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        #region place for your methods (4+)

        public string Reverse(string text, int start, int end)
        {
            if (string.IsNullOrEmpty(text)) return null;
            if (start < 0 || end >= text.Length || start > end) return null;

            char[] chars = text.ToCharArray();
            int l = start;
            int r = end;
            while (l < r)
            {
                char temp = chars[l];
                chars[l] = chars[r];
                chars[r] = temp;
                l++;
                r--;
            }
            return new string(chars);
        }

        public string AddSpaces(string input, int lineSize)
        {
            if (string.IsNullOrEmpty(input) || lineSize <= 0) return null;

            List<string> words = new List<string>();
            int start = 0;
            for (int i = 0; i <= input.Length; i++)
            {
                if (i == input.Length || input[i] == ' ')
                {
                    if (i > start)
                        words.Add(input.Substring(start, i - start));
                    start = i + 1;
                }
            }

            if (words.Count <= 1) return input;

            int letters = 0;
            for (int i = 0; i < words.Count; i++)
                letters += words[i].Length;

            if (letters + (words.Count - 1) > lineSize)
                return input;

            int totalSpaces = lineSize - letters;
            int gaps = words.Count - 1;
            int baseSpaces = totalSpaces / gaps;
            int extra = totalSpaces % gaps;

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < words.Count; i++)
            {
                sb.Append(words[i]);
                if (i < gaps)
                {
                    int count = baseSpaces;
                    if (i < extra) count++;
                    sb.Append(' ', count);
                }
            }
            return sb.ToString();
        }

        public char[] GetUnmatchedCodes(string text)
        {
            if (text == null) return null;

            bool[] used = new bool[127];
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c >= 32 && c <= 126)
                    used[c] = true;
            }

            List<char> result = new List<char>();
            for (int c = 32; c <= 126; c++)
            {
                if (!used[c])
                    result.Add((char)c);
            }
            return result.ToArray();
        }

        public string[] GetWords(string text)
        {
            if (text == null) return null;

            List<string> words = new List<string>();
            int start = -1;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                bool isPart = char.IsLetter(c) || c == '-' || c == '\'';

                if (isPart)
                {
                    if (start == -1) start = i;
                }
                else
                {
                    if (start != -1)
                    {
                        string word = text.Substring(start, i - start);
                        if (HasLetter(word))
                            words.Add(word);
                        start = -1;
                    }
                }
            }

            if (start != -1)
            {
                string word = text.Substring(start, text.Length - start);
                if (HasLetter(word))
                    words.Add(word);
            }

            return words.ToArray();
        }

        private bool HasLetter(string s)
        {
            for (int i = 0; i < s.Length; i++)
                if (char.IsLetter(s[i]))
                    return true;
            return false;
        }

        private bool IsVowel(char c)
        {
            string vowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";
            return vowels.IndexOf(c) != -1;
        }

        private bool IsSentenceEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }

        #endregion

        public string Task1(string text)
        {
            if (string.IsNullOrEmpty(text))
                return null;

            char[] result = text.ToCharArray();
            int i = 0;

            while (i < text.Length)
            {
                if (!(char.IsLetter(text[i]) || text[i] == '-' || text[i] == '\''))
                {
                    i++;
                }
                else
                {
                    int start = i;
                    while (i < text.Length && (char.IsLetter(text[i]) || text[i] == '-' || text[i] == '\''))
                        i++;

                    if (i - 1 > start)
                    {
                        string reversed = Reverse(text, start, i - 1);
                        if (reversed == null) return null;
                        for (int j = 0; j < reversed.Length; j++)
                            result[start + j] = reversed[j];
                    }
                }
            }

            return new string(result);
        }

        public string[] Task2(string text, int lineSize)
        {
            if (string.IsNullOrEmpty(text) || lineSize <= 0)
                return null;

            List<string> words = new List<string>();
            int start = 0;
            for (int i = 0; i <= text.Length; i++)
            {
                if (i == text.Length || text[i] == ' ')
                {
                    if (i > start)
                        words.Add(text.Substring(start, i - start));
                    start = i + 1;
                }
            }

            List<string> lines = new List<string>();
            string current = "";

            for (int i = 0; i < words.Count; i++)
            {
                string word = words[i];

                if (current.Length == 0)
                {
                    current = word;
                }
                else if (current.Length + 1 + word.Length <= lineSize)
                {
                    current += " " + word;
                }
                else
                {
                    bool many = false;
                    for (int k = 0; k < current.Length; k++)
                        if (current[k] == ' ') { many = true; break; }

                    if (many)
                        lines.Add(AddSpaces(current, lineSize));
                    else
                        lines.Add(current);

                    current = word;
                }
            }

            if (current.Length > 0)
                lines.Add(current);

            return lines.ToArray();
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            table = new (string, char)[0];

            if (string.IsNullOrEmpty(text) || n <= 0)
                return text;

            Dictionary<string, int> counts = new Dictionary<string, int>();
            List<string> order = new List<string>();

            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string pair = text.Substring(i, 2);
                    if (!counts.ContainsKey(pair))
                    {
                        counts[pair] = 0;
                        order.Add(pair);
                    }
                    counts[pair]++;
                }
            }

            if (order.Count == 0)
                return text;

            List<string> selected = new List<string>();
            bool[] taken = new bool[order.Count];

            for (int step = 0; step < n && step < order.Count; step++)
            {
                int bestIndex = -1;
                int bestCount = -1;

                for (int i = 0; i < order.Count; i++)
                {
                    if (taken[i]) continue;
                    int c = counts[order[i]];
                    if (c > bestCount)
                    {
                        bestCount = c;
                        bestIndex = i;
                    }
                }

                if (bestIndex == -1) break;
                taken[bestIndex] = true;
                selected.Add(order[bestIndex]);
            }

            char[] freeChars = GetUnmatchedCodes(text);
            if (freeChars == null || freeChars.Length == 0)
                return text;

            int pairsToUse = selected.Count;
            if (freeChars.Length < pairsToUse)
                pairsToUse = freeChars.Length;

            table = new (string, char)[pairsToUse];
            for (int i = 0; i < pairsToUse; i++)
                table[i] = (selected[i], freeChars[i]);

            StringBuilder sb = new StringBuilder();
            int pos = 0;

            while (pos < text.Length)
            {
                bool matched = false;

                if (pos + 1 < text.Length)
                {
                    string two = text.Substring(pos, 2);
                    for (int t = 0; t < table.Length; t++)
                    {
                        if (table[t].Item1 == two)
                        {
                            sb.Append(table[t].Item2);
                            pos += 2;
                            matched = true;
                            break;
                        }
                    }
                }

                if (!matched)
                {
                    sb.Append(text[pos]);
                    pos++;
                }
            }

            return sb.ToString();
        }

        public int[,] Task4(string text)
        {
            if (string.IsNullOrEmpty(text))
                return null;

            string[] words = GetWords(text);
            if (words == null || words.Length == 0)
                return null;

            int[] sylls = new int[words.Length];
            int maxSyll = 0;

            for (int i = 0; i < words.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < words[i].Length; j++)
                    if (IsVowel(words[i][j]))
                        count++;

                sylls[i] = count;
                if (count > maxSyll)
                    maxSyll = count;
            }

            if (maxSyll == 0)
                return null;

            int[] countBySyll = new int[maxSyll + 1];
            for (int i = 0; i < sylls.Length; i++)
            {
                if (sylls[i] > 0)
                    countBySyll[sylls[i]]++;
            }

            int[,] answer = new int[maxSyll, 2];
            for (int i = 1; i <= maxSyll; i++)
            {
                answer[i - 1, 0] = i;
                answer[i - 1, 1] = countBySyll[i];
            }

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            texts = null;

            if (symbols == null || symbols.Length == 0)
                return 0;

            texts = new string[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null)
                {
                    texts[i] = "";
                }
                else
                {
                    StringBuilder sb = new StringBuilder();
                    for (int j = 0; j < symbols[i].Length; j++)
                    {
                        char c = symbols[i][j];
                        sb.Append(c);
                        if (IsSentenceEnd(c))
                        {
                            int next = j + 1;
                            while (next < symbols[i].Length && symbols[i][next] == ' ')
                                next++;
                            if (next < symbols[i].Length)
                            {
                                sb.Append(Environment.NewLine);
                                j = next - 1;
                            }
                        }
                    }
                    texts[i] = sb.ToString();
                }
            }

            if (words == null || words.Length != symbols.Length)
                words = new string[symbols.Length][];

            HashSet<string> allUnique = new HashSet<string>();

            for (int i = 0; i < texts.Length; i++)
            {
                List<string> unique = new List<string>();

                if (words[i] != null)
                {
                    for (int j = 0; j < words[i].Length; j++)
                    {
                        if (!string.IsNullOrEmpty(words[i][j]) && !unique.Contains(words[i][j]))
                            unique.Add(words[i][j]);
                    }
                }

                string text = texts[i];
                int start = -1;

                for (int pos = 0; pos <= text.Length; pos++)
                {
                    bool end = (pos == text.Length);
                    char c = end ? ' ' : text[pos];

                    bool isPart = !end && (char.IsLetter(c) || c == '-' || c == '\'');

                    if (isPart)
                    {
                        if (start == -1) start = pos;
                    }
                    else
                    {
                        if (start != -1)
                        {
                            string word = text.Substring(start, pos - start).ToLower();
                            if (HasLetter(word) && !unique.Contains(word))
                                unique.Add(word);
                            start = -1;
                        }
                    }
                }

                words[i] = unique.ToArray();
                for (int j = 0; j < words[i].Length; j++)
                    allUnique.Add(words[i][j]);
            }

            return allUnique.Count;
        }
    }
}
