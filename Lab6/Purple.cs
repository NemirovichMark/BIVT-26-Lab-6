using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)


        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here

            const string WordPattern =
                @"(?<![\p{L}\p{N}'`-])\p{L}+(?:[-'`]\p{L}+)*(?![\p{L}\p{N}'`-])";

            string Reverse(string text, int start, int end)
            {
                if (text == null || start < 0 || end < start || end >= text.Length)
                    return null;

                char[] chars = text.ToCharArray();
                Array.Reverse(chars, start, end - start + 1);
                return new string(chars);
            }

            if (string.IsNullOrWhiteSpace(text))
                return answer;

            answer = System.Text.RegularExpressions.Regex.Replace(text.TrimEnd(), WordPattern,
                m => Reverse(m.Value, 0, m.Length - 1));

            // end

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here

            string AddSpaces(string input, int lineSize)
            {
                if (string.IsNullOrWhiteSpace(input) || lineSize <= 0)
                    return null;

                string[] words = System.Text.RegularExpressions.Regex.Split(input.Trim(), @"\s+");
                int gaps = words.Length - 1;
                int spaces = lineSize - System.Linq.Enumerable.Sum(words, word => word.Length);
                if (spaces < gaps)
                    return null;
                if (gaps == 0)
                    return words[0];

                var line = new System.Text.StringBuilder(words[0]);
                for (int i = 0; i < gaps; i++)
                {
                    // Остаток от деления распределяем по первым промежуткам.
                    line.Append(' ', spaces / gaps + (i < spaces % gaps ? 1 : 0));
                    line.Append(words[i + 1]);
                }
                return line.ToString();
            }

            if (string.IsNullOrWhiteSpace(text) || lineSize <= 0)
                return answer;

            string[] words = System.Text.RegularExpressions.Regex.Split(text.Trim(), @"\s+");
            if (Array.Exists(words, word => word.Length > lineSize))
                return answer;

            answer = new string[words.Length];
            int count = 0;
            var line = new System.Text.StringBuilder(words[0]);
            for (int i = 1; i < words.Length; i++)
            {
                if (line.Length + 1 + words[i].Length <= lineSize)
                    line.Append(' ').Append(words[i]);
                else
                {
                    answer[count++] = AddSpaces(line.ToString(), lineSize);
                    line.Clear().Append(words[i]);
                }
            }

            // В тестах последняя строка остаётся без выравнивания.
            answer[count++] = line.ToString();
            Array.Resize(ref answer, count);

            // end

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here

            char[] GetUnmatchedCodes(string input, int count)
            {
                if (count > 95)
                    return null;

                char[] result = new char[count];
                int index = 0;
                for (int i = 32; i <= 126 && index < count; i++)
                    if (input.IndexOf((char)i) < 0)
                        result[index++] = (char)i;

                return index == count ? result : null;
            }

            if (string.IsNullOrWhiteSpace(text) || n < 0)
                return answer;

            char[] codes = GetUnmatchedCodes(text, n);
            if (codes == null)
                return answer;

            // Учитываем пересечения. При равной частоте сохраняется порядок появления.
            var matches = System.Text.RegularExpressions.Regex.Matches(text, @"(?=(\p{L}{2}))");
            var letters = System.Linq.Enumerable.Cast<System.Text.RegularExpressions.Match>(matches);
            var groups = System.Linq.Enumerable.GroupBy(letters, m => m.Groups[1].Value);
            var sorted = System.Linq.Enumerable.OrderByDescending(groups,
                group => System.Linq.Enumerable.Count(group));
            var first = System.Linq.Enumerable.Take(sorted, n);
            string[] pairs = System.Linq.Enumerable.ToArray(
                System.Linq.Enumerable.Select(first, group => group.Key));
            if (pairs.Length < n)
                return answer;

            table = new (string, char)[n];
            answer = text.TrimEnd();
            for (int i = 0; i < n; i++)
            {
                table[i] = (pairs[i], codes[i]);
                answer = answer.Replace(pairs[i], codes[i].ToString());
            }

            // end

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here

            const string WordPattern =
                @"(?<![\p{L}\p{N}'`-])\p{L}+(?:[-'`]\p{L}+)*(?![\p{L}\p{N}'`-])";

            string[] GetWords(string text)
            {
                if (string.IsNullOrWhiteSpace(text))
                    return null;

                var matches = System.Text.RegularExpressions.Regex.Matches(text, WordPattern);
                string[] words = new string[matches.Count];
                for (int i = 0; i < matches.Count; i++)
                    words[i] = matches[i].Value;
                return words.Length == 0 ? null : words;
            }

            int CountSyllables(string word)
            {
                const string vowels = "аеёиоуыэюяaeiouy";
                return Math.Max(1, System.Linq.Enumerable.Count(word.ToLowerInvariant(), c => vowels.IndexOf(c) >= 0));
            }

            string[] words = GetWords(text);
            if (words == null)
                return answer;

            int[] counts = Array.ConvertAll(words, CountSyllables);
            answer = new int[System.Linq.Enumerable.Max(counts), 2];
            for (int i = 0; i < answer.GetLength(0); i++)
                answer[i, 0] = i + 1;

            foreach (int count in counts)
                answer[count - 1, 1]++;

            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here

            const string WordPattern =
                @"(?<![\p{L}\p{N}'`-])\p{L}+(?:[-'`]\p{L}+)*(?![\p{L}\p{N}'`-])";

            string[] GetWords(string text)
            {
                if (string.IsNullOrWhiteSpace(text))
                    return null;

                var matches = System.Text.RegularExpressions.Regex.Matches(text, WordPattern);
                string[] words = new string[matches.Count];
                for (int i = 0; i < matches.Count; i++)
                    words[i] = matches[i].Value;
                return words.Length == 0 ? null : words;
            }

            string FormatArticle(string text)
            {
                // Точку внутри десятичной дроби пропускаем.
                return System.Text.RegularExpressions.Regex.Replace(text.Trim(), @"(?<=[.!?])(?![.!?])(?!(?<=\d\.)\d)\s*(?=\S)",
                    Environment.NewLine);
            }

            if (symbols == null || symbols.Length == 0 ||
                Array.Exists(symbols, row => row == null || string.IsNullOrWhiteSpace(new string(row))))
                return answer;

            texts = new string[symbols.Length];
            string[][] result = new string[symbols.Length][];
            for (int i = 0; i < symbols.Length; i++)
            {
                string article = new string(symbols[i]);
                texts[i] = FormatArticle(article);
                string[] known = words != null && i < words.Length ? words[i] : null;
                string[] previous = Array.FindAll(known ?? Array.Empty<string>(),
                    w => !string.IsNullOrWhiteSpace(w));
                previous = Array.ConvertAll(previous, w => w.Trim().ToLowerInvariant());
                previous = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Distinct(previous));

                string[] found = GetWords(article.ToLowerInvariant()) ?? Array.Empty<string>();
                string[] missing = System.Linq.Enumerable.ToArray(
                    System.Linq.Enumerable.Except(found, previous));
                result[i] = new string[previous.Length + missing.Length];
                previous.CopyTo(result[i], 0);
                missing.CopyTo(result[i], previous.Length);
                answer += missing.Length;
            }
            words = result;

            // end

            return answer;
        }
    }
}
