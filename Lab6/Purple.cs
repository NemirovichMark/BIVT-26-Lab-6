using System;

namespace Lab6
{
    public class Purple
    {
        #region place for your methods (4+)

        private string[] GetParts(string text)
        {
            return System.Text.RegularExpressions.Regex.Split(text, @" +").Where(s => s.Length > 0).ToArray();
        }

        public string AddSpaces(string input, int lineSize)
        {
            string[] parts = GetParts(input);
            int gaps = parts.Length - 1;
            int spaces = lineSize - parts.Sum(s => s.Length);
            if (parts.Length == 0 || lineSize <= 0 || spaces < gaps)
                return null;
            if (gaps == 0)
                return parts[0];

            int basic = spaces / gaps;
            int extra = spaces % gaps;
            string result = parts[0];
            for (int i = 0; i < gaps; i++)
            {
                int count = basic + (i < extra ? 1 : 0);
                result += new string(' ', count) + parts[i + 1];
            }
            return result;
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (text.Length == 0 || n < 0 || n > 95)
                return null;
            if (n == 0)
                return new char[0];

            char[] codes = new char[n];
            int count = 0;
            for (int i = 32; i <= 126; i++)
            {
                char code = (char)i;
                if (!text.Contains(code))
                {
                    codes[count++] = code;
                    if (count == n)
                        return codes;
                }
            }
            return null;
        }

        private string[] GetPairs(string text, int n)
        {
            return System.Text.RegularExpressions.Regex.Matches(text, @"(?=(\p{L}{2}))")
                .Cast<System.Text.RegularExpressions.Match>()
                .Select(m => m.Groups[1].Value)
                .GroupBy(pair => pair)
                .OrderByDescending(group => group.Count())
                .Take(n)
                .Select(group => group.Key)
                .ToArray();
        }

        public string[] GetWords(string text)
        {
            string[] result = System.Text.RegularExpressions.Regex.Matches(text, @"[\p{L}\d'\x60-]+")
                .Cast<System.Text.RegularExpressions.Match>()
                .Select(m => m.Value)
                .Where(word => !System.Text.RegularExpressions.Regex.IsMatch(word, @"\d") && System.Text.RegularExpressions.Regex.IsMatch(word, @"\p{L}"))
                .ToArray();
            return result.Length == 0 ? null : result;
        }

        private int CountSyllables(string word)
        {
            const string vowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";
            return Math.Max(1, word.Count(c => vowels.Contains(c)));
        }

        private string FormatArticle(char[] symbols)
        {
            string text = System.Text.RegularExpressions.Regex.Replace(new string(symbols), @"\s+\z", "");
            return System.Text.RegularExpressions.Regex.Replace(text, @"((?:[!?]|(?<!\d)\.|\.(?!\d))+)\s*(?=[^.!?\s])", "$1" + Environment.NewLine);
        }

        private string LowerWord(string word)
        {
            const string upper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюяabcdefghijklmnopqrstuvwxyz";
            char[] capitals = upper.ToArray();
            char[] letters = word.ToArray();
            for (int i = 0; i < letters.Length; i++)
            {
                int index = Array.IndexOf(capitals, letters[i]);
                if (index >= 0)
                    letters[i] = lower[index];
            }
            return new string(letters);
        }

        private string[] Vocabulary(string text)
        {
            string[] items = GetWords(text) ?? new string[0];
            return items.Select(LowerWord).Distinct().ToArray();
        }

        #endregion

        public string Reverse(string text, int start, int end)
        {
            if (text.Length == 0)
                return null;
            if (start < 0 || end >= text.Length || start > end)
                return null;
            string result = "";
            for (int i = 0; i < start; i++)
                result += text[i];
            for (int i = end; i >= start; i--)
                result += text[i];
            for (int i = end + 1; i < text.Length; i++)
                result += text[i];
            return result;
        }

        public string Task1(string text)
        {
            string answer = null;

            // code here
            if (text.Length == 0)
                return null;

            answer = text;
            int start = -1;
            char[] symbols = { '-', '\'' };
            for (int i = 0; i < text.Length; i++)
            {
                if ((System.Text.RegularExpressions.Regex.IsMatch("" + text[i], @"\p{L}") || symbols.Contains(text[i])) && start == -1)
                    start = i;
                if (!System.Text.RegularExpressions.Regex.IsMatch("" + text[i], @"\p{L}") && start != -1 && !symbols.Contains(text[i]))
                {
                    int end = i - 1;
                    if (start == 0 || !System.Text.RegularExpressions.Regex.IsMatch("" + text[start - 1], @"\d"))
                        answer = Reverse(answer, start, end);
                    start = -1;
                }
            }
            if (start != -1)
                answer = Reverse(answer, start, text.Length - 1);
            int last = answer.Length - 1;
            while (last >= 0 && (answer[last] == ' ' || answer[last] == '\n' || answer[last] == '\r'))
                last--;
            string result = "";
            for (int i = 0; i <= last; i++)
                result += answer[i];
            answer = result;
            // end

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            string[] parts = GetParts(System.Text.RegularExpressions.Regex.Replace(text, @"[\r\n]+\z", ""));
            if (lineSize > 0 && parts.Length > 0 && parts.All(s => s.Length <= lineSize))
            {
                answer = new string[parts.Length];
                int count = 0;
                string line = parts[0];
                for (int i = 1; i < parts.Length; i++)
                {
                    if (line.Length + 1 + parts[i].Length <= lineSize)
                        line += " " + parts[i];
                    else
                    {
                        answer[count++] = AddSpaces(line, lineSize);
                        line = parts[i];
                    }
                }
                answer[count++] = line;
                Array.Resize(ref answer, count);
            }
            // end

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            char[] codes = GetUnmatchedCodes(text, n);
            if (codes != null && n == 0)
            {
                table = new (string, char)[0];
                answer = text;
            }
            else if (codes != null)
            {
                string[] pairs = GetPairs(text, n);
                if (pairs.Length == n)
                {
                    table = new (string, char)[n];
                    answer = System.Text.RegularExpressions.Regex.Replace(text, @"[ \r\n]+\z", "");
                    for (int i = 0; i < n; i++)
                    {
                        table[i] = (pairs[i], codes[i]);
                        char code = codes[i];
                        answer = System.Text.RegularExpressions.Regex.Replace(answer, pairs[i], match => "" + code);
                    }
                }
            }
            // end

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string[] words = GetWords(text);
            if (words != null)
            {
                int[] counts = words.Select(CountSyllables).ToArray();
                int max = counts.Max();
                answer = new int[max, 2];
                for (int i = 0; i < max; i++)
                    answer[i, 0] = i + 1;
                foreach (int count in counts)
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
            if (symbols.Length > 0 && words.Length <= symbols.Length)
            {
                Array.Resize(ref words, symbols.Length);
                texts = new string[symbols.Length];
                for (int i = 0; i < symbols.Length; i++)
                {
                    texts[i] = FormatArticle(symbols[i]);
                    string[] oldWords = words[i] ?? new string[0];
                    string[] known = oldWords.SelectMany(Vocabulary).Distinct().ToArray();
                    string[] added = Vocabulary(texts[i]).Except(known).ToArray();
                    words[i] = known.Concat(added).ToArray();
                    answer += added.Length;
                }
            }
            // end

            return answer;
        }
    }
}
