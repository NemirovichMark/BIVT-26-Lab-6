using System;

namespace Lab6
{
    public class Purple
    {
        public bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'';
        }

        public string Reverse(string text, int start, int end)
        {
            if (text == null) return null;
            if (start < 0 || end >= text.Length || start > end) return text;

            char[] chars = text.ToCharArray();

            while (start < end)
            {
                char temp = chars[start];
                chars[start] = chars[end];
                chars[end] = temp;
                start++;
                end--;
            }

            return new string(chars);
        }

        public string AddSpaces(string input, int lineSize)
        {
            if (input == null) return null;

            string[] words = input.Split(' ');

            if (words.Length == 1) return input;

            int lettersCount = 0;
            for (int i = 0; i < words.Length; i++)
            {
                lettersCount += words[i].Length;
            }

            int gaps = words.Length - 1;
            int totalSpaces = lineSize - lettersCount; 
            if (totalSpaces < gaps) return input;

            int baseSpaces = totalSpaces / gaps;
            int extra = totalSpaces % gaps;

            string result = "";
            for (int i = 0; i < words.Length; i++)
            {
                result += words[i];

                if (i < gaps)
                {
                    int spaces = baseSpaces;
                    if (i < extra) spaces++;
                    result += new string(' ', spaces);
                }
            }

            return result;
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (text == null || n <= 0) return null;

            char[] codes = new char[n];
            int count = 0;

            for (int code = 32; code <= 126 && count < n; code++)
            {
                char c = (char)code;
                if (text.IndexOf(c) < 0)
                {
                    codes[count] = c;
                    count++;
                }
            }

            if (count < n) return null;
            return codes;
        }

        public bool IsLetter(char c)
        {
            return char.IsLetter(c);
        }

        public int FindIndex(string[] items, int count, string value)
        {
            for (int i = 0; i < count; i++)
            {
                if (items[i] == value) return i;
            }
            return -1;
        }

        public string[] GetWords(string text)
        {
            if (text == null) return null;

            string[] words = new string[text.Length / 2 + 1];
            int count = 0;
            int i = 0;

            while (i < text.Length)
            {
                if (IsWordChar(text[i]) || char.IsDigit(text[i]))
                {
                    int start = i;
                    bool hasLetter = false;
                    bool hasDigit = false;

                    while (i < text.Length && (IsWordChar(text[i]) || char.IsDigit(text[i])))
                    {
                        if (char.IsLetter(text[i])) hasLetter = true;
                        if (char.IsDigit(text[i])) hasDigit = true;
                        i++;
                    }

                    if (hasLetter && !hasDigit)
                    {
                        words[count] = text.Substring(start, i - start);
                        count++;
                    }
                }
                else
                {
                    i++;
                }
            }

            string[] result = new string[count];
            for (int k = 0; k < count; k++)
            {
                result[k] = words[k];
            }

            return result;
        }

        private bool IsVowel(char c)
        {
            string vowels = "аеёиоуыэюяaeiouy";
            return vowels.IndexOf(char.ToLower(c)) >= 0;
        }

        private int CountSyllables(string word)
        {
            int count = 0;
            for (int i = 0; i < word.Length; i++)
            {
                if (IsVowel(word[i])) count++;
            }

            if (count == 0) return 1;
            return count;
        }

        private bool IsEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }

        private string BuildText(char[] symbols)
        {
            string s = new string(symbols);
            string result = "";
            int i = 0;
        
            while (i < s.Length)
            {
                char c = s[i];
        
                if (IsEnd(c))
                {
                    int j = i;
                    while (j < s.Length && IsEnd(s[j]))
                    {
                        j++;
                    }
        
                    bool isSentenceEnd = (j == s.Length) || s[j] == ' ';
        
                    result += s.Substring(i, j - i);
                    i = j;
        
                    if (isSentenceEnd)
                    {
                        while (i < s.Length && s[i] == ' ')
                        {
                            i++;
                        }
        
                        if (i < s.Length) result += "\r\n";
                    }
                }
                else
                {
                    result += c;
                    i++;
                }
            }
        
            return result.Trim();
        }

        private bool Contains(string[] items, int count, string word)
        {
            for (int i = 0; i < count; i++)
            {
                if (items[i] != null && items[i].ToLower() == word) return true;
            }
            return false;
        }

        private string[] GetUniqueWords(string text)
        {
            string[] all = GetWords(text);
            string[] unique = new string[all.Length];
            int count = 0;

            for (int i = 0; i < all.Length; i++)
            {
                string w = all[i].ToLower();
                if (!Contains(unique, count, w))
                {
                    unique[count] = w;
                    count++;
                }
            }

            string[] result = new string[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = unique[i];
            }
            return result;
        }

        public string Task1(string text)
        {
            string answer = null;

            if (text == null) return null;

            answer = text;
            int i = 0;

            while (i < answer.Length)
            {
                if (IsWordChar(answer[i]) || char.IsDigit(answer[i]))
                {
                    int start = i;
                    bool hasDigit = false;

                    while (i < answer.Length && (IsWordChar(answer[i]) || char.IsDigit(answer[i])))
                    {
                        if (char.IsDigit(answer[i])) hasDigit = true;
                        i++;
                    }
                    int end = i - 1;

                    if (!hasDigit)
                    {
                        answer = Reverse(answer, start, end);
                    }
                }
                else
                {
                    i++;
                }
            }

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            if (text == null || lineSize <= 0) return null;

            string[] words = text.Split(' ');
            if (words.Length == 0) return null;

            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > lineSize) return null;
            }

            string[] lines = new string[words.Length];
            int count = 0;
            string current = "";

            for (int i = 0; i < words.Length; i++)
            {
                if (current == "")
                {
                    current = words[i];
                }
                else if (current.Length + 1 + words[i].Length <= lineSize)
                {
                    current = current + " " + words[i];
                }
                else
                {
                    lines[count] = AddSpaces(current, lineSize);
                    count++;
                    current = words[i];
                }
            }

            lines[count] = current;
            count++;

            answer = new string[count];
            for (int i = 0; i < count;  i++)
            {
                answer[i] = lines[i];
            }

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            if (text == null || n < 0) return null;

            if (n == 0)
            {
                table = new (string, char)[0];
                return text;
            }

            if (text.Length < 2) return null;

            string[] pairs = new string[text.Length];
            int[] counts = new int[text.Length];
            int pairsCount = 0;

            for (int i = 0; i < text.Length - 1; i++)
            {
                if (IsLetter(text[i]) && IsLetter(text[i + 1]))
                {
                    string pair = text.Substring(i, 2);
                    int index = FindIndex(pairs, pairsCount, pair);

                    if (index >= 0)
                    {
                        counts[index]++;
                    }
                    else
                    {
                        pairs[pairsCount] = pair;
                        counts[pairsCount] = 1;
                        pairsCount++;
                    }
                }
            }

            if (pairsCount < n) return null;

            char[] codes = GetUnmatchedCodes(text, n);
            if (codes == null) return null;

            (string, char)[] result = new (string, char)[n];

            for (int k = 0; k < n; k++)
            {
                int b = 0;
                for (int i = 1; i < pairsCount; i++)
                {
                    if (counts[i] > counts[b]) b = i;
                }

                result[k] = (pairs[b], codes[k]);
                counts[b] = -1;
            }

            answer = text;
            for (int k = 0; k < n; k++)
            {
                answer = answer.Replace(result[k].Item1, result[k].Item2.ToString());
            }

            table = result;

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            if (text == null) return null;

            string[] words = GetWords(text);
            if (words.Length == 0) return null;

            int[] syllables = new int[words.Length];
            int max = 0;

            for (int i = 0; i < words.Length; i++)
            {
                syllables[i] = CountSyllables(words[i]);
                if (syllables[i] > max) max = syllables[i];
            }

            answer = new int[max, 2];
            for (int i = 0; i < max; i++)
            {
                answer[i, 0] = i + 1;
            }

            for (int i = 0; i < words.Length; i++)
            {
                answer[syllables[i] - 1, 1]++;
            }

            return answer;
        }
        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            if (symbols == null || words == null || symbols.Length != words.Length) return 0;

            texts = new string[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null) continue;

                texts[i] = BuildText(symbols[i]);

                string[] unique = GetUniqueWords(texts[i]);

                string[] old = words[i];
                if (old == null) old = new string[0];

                string[] missing = new string[unique.Length];
                int missingCount = 0;

                for (int k = 0; k < unique.Length; k++)
                {
                    if (!Contains(old, old.Length, unique[k]))
                    {
                        missing[missingCount] = unique[k];
                        missingCount++;
                    }
                }

                string[] updated = new string[old.Length + missingCount];
                for (int k = 0; k < old.Length; k++)
                {
                    updated[k] = old[k];
                }
                for (int k = 0; k < missingCount; k++)
                {
                    updated[old.Length + k] = missing[k];
                }

                words[i] = updated;
                answer += missingCount;
            }

            return answer;
        }
    }
}
