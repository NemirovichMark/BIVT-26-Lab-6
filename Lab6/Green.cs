using System;
using System.Linq;

namespace Lab6
{
    public class Green
    {
        #region place for your methods (2+)

        public string[] GetWords(string text)
        {
            char[] su = { '.', '!', '?', ',', ':', '"', ';', '–',
                  '(', ')', '[', ']', '{', '}', '/', ' ' };

            char[] separators = su.Concat(text.Where(char.IsSeparator))
                                  .Distinct()
                                  .ToArray();

            const string marks = "-'`";

            return text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Where(w => w.Any(char.IsLetter))
                .Where(w => !w.Any(c => !char.IsLetter(c) && !marks.Contains(c)))
                .ToArray();
        }

        private int LetterOrder(char c)
        {
            c = char.ToLowerInvariant(c);

            return c == 'ё' ? 2 * 'е' + 1 : 2 * c;
        }

        public int CompareStrings(string str1, string str2)
        {
            for (int i = 0; i < str1.Length && i < str2.Length; i++)
            {
                int a = LetterOrder(str1[i]);
                int b = LetterOrder(str2[i]);

                if (a < b)
                    return -1;

                if (a > b)
                    return 1;
            }

            if (str1.Length < str2.Length)
                return -1;

            if (str1.Length > str2.Length)
                return 1;

            return 0;
        }

        private string[] GetSentences(string text)
        {
            int[] ends = Enumerable.Range(0, text.Length)
                .Where(i => ".!?".Contains(text[i]))
                .Where(i => !(i + 1 < text.Length &&
                              ".!?".Contains(text[i + 1])))
                .Where(i => !(text[i] == '.' &&
                              i > 0 &&
                              i + 1 < text.Length &&
                              char.IsDigit(text[i - 1]) &&
                              char.IsDigit(text[i + 1])))
                .ToArray();

            return ends.Select((end, i) =>
            {
                int start = i == 0 ? 0 : ends[i - 1] + 1;

                return text.Substring(start, end - start + 1).Trim();
            }).ToArray();
        }
        #endregion

        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer;

            // code here

            text = text.ToLowerInvariant();

            char[] arr = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя".ToArray();

            double total = text.Count(char.IsLetter);

            answer = new (char, double)[text
                .Where(x => arr.Contains(x))
                .Distinct()
                .Count()];

            int t = 0;

            for (int j = 0; j < arr.Length; j++)
            {
                if (text.Contains(arr[j]))
                {
                    answer[t] = (arr[j], text.Count(x => x == arr[j]) / total);
                    t++;
                }
            }

            // end

            return answer;
        }

        public char[] Task2(string text)
        {
            char[] answer;

            // code here

            answer = GetWords(text)
                .Select(word => char.ToLowerInvariant(word[0]))
                .GroupBy(c => c)
                .OrderByDescending(group => group.Count())
                .ThenBy(group => LetterOrder(group.Key))
                .Select(group => group.Key)
                .ToArray();

            // end

            return answer;
        }

        public string[] Task3(string text, string sequence)
        {
            string[] answer;

            // code here

            answer = GetWords(text)
                .Where(word => word.Contains(sequence))
                .Distinct()
                .ToArray();

            // end

            return answer;
        }

        public string[] Task4(string surnames)
        {
            string[] answer;

            // code here

            answer = surnames.Split(',',
                StringSplitOptions.TrimEntries |
                StringSplitOptions.RemoveEmptyEntries);

            for (int i = 1; i < answer.Length; i++)
            {
                string current = answer[i];
                int j = i - 1;

                while (j >= 0 && CompareStrings(answer[j], current) > 0)
                {
                    answer[j + 1] = answer[j];
                    j--;
                }

                answer[j + 1] = current;
            }

            // end

            return answer;
        }

        public (int, double) Task5(char[][] symbols, out string[][] sentences)
        {
            (int, double) answer = (0, 0d);

            // code here

            sentences = symbols
                .Select(row => GetSentences(new string(row)))
                .ToArray();

            int[] counts = sentences
                .Select(row => row.Length)
                .ToArray();

            if (counts.Length > 0)
                answer = (counts.Max(), counts.Average());

            // end

            return answer;
        }
    }
}
