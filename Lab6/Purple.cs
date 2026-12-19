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
            char[] su = new char[] { '.', '!', '?', ',', ':', '\"', ';', '–',
                             '(', ')', '[', ']', '{', '}', '/', ' ' };

            string[] words = text.Split(su);

            char[] signs = text.Where(c => su.Contains(c)).ToArray();

            var result = words.Select((word, i) =>
            {
                if (!word.Any(char.IsDigit))
                    word = Reverse(word, 0, word.Length - 1);

                if (i < signs.Length)
                    word += signs[i];

                return word;
            });

            answer = string.Concat(result);
            // end

            return answer;
        }

        public string Reverse(string text, int start, int end)
        {
            return new string(text.Select((c, i) =>
                i >= start && i <= end ? text[end - i + start] : c).ToArray());
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;
            // code here
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int line = 0;
            int length = 0;

            string[] lines = words.GroupBy(word =>
            {
                if (length > 0 && length + 1 + word.Length > lineSize)
                {
                    line++;
                    length = 0;
                }

             if (length > 0)
                    length++;

                length += word.Length;

                return line;
            })
            .Select(group => string.Join(" ", group))
            .ToArray();

            answer = lines.Select((s, i) =>
            {
             if (i == lines.Length - 1)
                    return s;

                return AddSpaces(s, lineSize);
            }).ToArray();

            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here

            var pairs = Enumerable.Range(0, Math.Max(0, text.Length - 1))
                .Where(i => char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                .Select(i => text.Substring(i, 2))
         .GroupBy(pair => pair)
                .OrderByDescending(group => group.Count())
                .Take(n)
                .Select(group => group.Key);

            char[] codes = GetUnmatchedCodes(text, n);

            table = pairs.Zip(codes, (pair, code) => (pair, code)).ToArray();

            answer = table.Aggregate(text, (result, item) =>
                result.Replace(item.Item1, item.Item2.ToString()));

            // end

            return answer;
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            return Enumerable.Range(32, 95)
                .Select(i => (char)i)
                .Where(c => !text.Contains(c))
                .Take(n)
                .ToArray();
        }




        public string AddSpaces(string input, int lineSize) {
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int gaps = words.Length - 1;

            if (gaps <= 0)
                return string.Join(" ", words);

            int letters = words.Sum(word => word.Length);
            int spaces = lineSize - letters;

            if (spaces <= gaps)
                return string.Join(" ", words);

            int each = spaces / gaps;
            int extra = spaces % gaps;

            var parts = words.Select((word, i) =>
            {
                if (i == words.Length - 1)
                    return word;

                int count = each;

                if (i < extra)
                    count++;

                return word + new string(' ', count);
            });

            return string.Concat(parts);
        }
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here

            string vowels = "аеёиоуыэюяaeiouy";

            int[] syllables = GetWords(text)
                .Select(word => word.ToLowerInvariant().Count(c => vowels.Contains(c)))
                .Select(count => Math.Max(1, count))
                .ToArray();

            int max = syllables.DefaultIfEmpty(0).Max();

            answer = new int[max, 2];

            for (int i = 0; i < max; i++)
            {
                answer[i, 0] = i + 1;
                answer[i, 1] = syllables.Count(count => count == i + 1);
            }

            // end

            return answer;
        }
        public string[] GetWords(string text)
        {
            char[] su = { '.', '!', '?', ',', ':', '"', ';', '–',
                  '(', ')', '[', ']', '{', '}', '/', ' ' };

            char[] separators = su.Concat(text.Where(char.IsSeparator))
                                  .Distinct()
                                  .ToArray();

            return text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Where(word => word.Any(char.IsLetter))
                .Where(word => word.All(c => char.IsLetter(c) ||
                                             c == '-' || c == '\'' || c == '`'))
                .ToArray();
        }
        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here

            string[] articles = symbols.Select(row => new string(row)).ToArray();

            texts = articles.Select(FormatArticle).ToArray();

            string[][] previous = words;

            var existing = articles.Select((article, i) =>
                i < previous.Length && previous[i] != null
                    ? previous[i].Where(w => !string.IsNullOrWhiteSpace(w))
                                 .Select(w => w.ToLowerInvariant())
                                 .Distinct()
                                 .ToArray()
                    : Array.Empty<string>()).ToArray();

            words = articles.Select((article, i) =>
                existing[i].Union(GetWords(article)
                .Select(w => w.ToLowerInvariant()))
                .ToArray()).ToArray();

            answer = words.Sum(row => row.Length) - existing.Sum(row => row.Length);

            // end

            return answer;
        }
        private string FormatArticle(string article)
        {
            var parts = article.Select((c, i) =>
            {
                if (i > 0 && c == ' ' && ".!?".Contains(article[i - 1]))
                    return Environment.NewLine;

                return c.ToString();
            });

            return string.Concat(parts);
        }




    }
}
