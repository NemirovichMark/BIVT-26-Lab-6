using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region place for your methods 

        public string Reverse(string text, int start, int end)
        {
            if (text == null || start < 0 ||
                end >= text.Length || start > end)
                return null;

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
            if (input == null || lineSize <= 0)
                return null;

            string[] words = input.Split(
                new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 0)
                return null;

            int letters = words.Sum(w => w.Length);

            if (letters + words.Length - 1 > lineSize)
                return null;

            if (words.Length == 1)
                return words[0];

            int spaces = lineSize - letters;
            int gaps = words.Length - 1;

            int normalSpaces = spaces / gaps;
            int extraSpaces = spaces % gaps;

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                result.Append(words[i]);

                if (i < gaps)
                {
                    int count = normalSpaces;

                    if (i < extraSpaces)
                        count++;

                    result.Append(' ', count);
                }
            }

            return result.ToString();
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (text == null || n <= 0)
                return null;

            char[] codes = Enumerable.Range(32, 95)
                .Select(x => (char)x)
                .Where(c => !text.Contains(c.ToString()))
                .Take(n)
                .ToArray();

            if (codes.Length < n)
                return null;

            return codes;
        }

        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return null;

            string[] words = Regex.Matches(
                    text, @"(?<![\p{L}\d'\-])[\p{L}'\-]+(?![\p{L}\d'\-])")
                .Cast<Match>()
                .Select(m => m.Value)
                .Where(w => Regex.IsMatch(w, @"\p{L}"))
                .ToArray();

            return words.Length == 0 ? null : words;
        }

        public int CountSyllables(string word)
        {
            string vowels = "аеёиоуыэюяaeiouy";

            int count = word.ToLowerInvariant()
                .Count(c => vowels.Contains(c.ToString()));

            return Math.Max(1, count);
        }

        public string[] GetPairs(string text)
        {
            return Regex.Matches(
                    text, @"(?=(\p{L}{2}))")
                .Cast<Match>()
                .Select(m => m.Groups[1].Value)
                .ToArray();
        }

        public string RestoreText(char[] symbols)
        {
            string text = new string(symbols);

            // точка между двумя цифрами (1.6) не считается концом предложения
            string[] sentences = Regex.Matches(
                    text, @"(?:[^.!?]|(?<=\d)\.(?=\d))+[.!?]*|[.!?]+")
                .Cast<Match>()
                .Select(m => m.Value.Trim())
                .Where(s => s.Length > 0)
                .ToArray();

            return string.Join(Environment.NewLine, sentences);
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here

            if (!string.IsNullOrEmpty(text))
            {
                answer = text;

                Match[] matches = Regex.Matches(
                        text, @"(?<![\p{L}\d'\-])[\p{L}'\-]+(?![\p{L}\d'\-])")
                    .Cast<Match>()
                    .Where(m => Regex.IsMatch(m.Value, @"\p{L}"))
                    .ToArray();

                foreach (Match match in matches)
                {
                    answer = Reverse(
                        answer,
                        match.Index,
                        match.Index + match.Length - 1);
                }

                answer = answer.TrimEnd();
            }

            // end

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here

            if (string.IsNullOrWhiteSpace(text) || lineSize <= 0)
                return answer;

            string[] words = text.Split(
                new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            if (words.Any(w => w.Length > lineSize))
                return answer;

            string[] lines = new string[words.Length];

            int count = 0;
            string current = "";

            foreach (string word in words)
            {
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
                    lines[count] = AddSpaces(current, lineSize);
                    count++;

                    current = word;
                }
            }

            if (current.Length > 0)
            {
                lines[count] = current;
                count++;
            }

            Array.Resize(ref lines, count);

            answer = lines;

            // end

            return answer;
        }

        public string Task3(string text, int n,
            out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here

            if (string.IsNullOrEmpty(text) || n < 0)
                return answer;

            if (n == 0)
            {
                table = Array.Empty<(string, char)>();
                return text;
            }

            string[] pairs = GetPairs(text)
                .GroupBy(p => p)
                .Where(g => g.Count() > 1)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .Take(n)
                .ToArray();

            if (pairs.Length < n)
                return answer;

            char[] codes = GetUnmatchedCodes(text, n);

            if (codes == null)
                return answer;

            table = new (string, char)[n];

            answer = text;

            for (int i = 0; i < n; i++)
            {
                table[i] = (pairs[i], codes[i]);

                answer = answer.Replace(
                    pairs[i], codes[i].ToString());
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

            if (words == null || words.Length == 0)
                return answer;

            int[] syllables = words
                .Select(w => CountSyllables(w))
                .ToArray();

            int max = syllables.Max();

            answer = new int[max, 2];

            for (int i = 0; i < max; i++)
            {
                answer[i, 0] = i + 1;
            }

            foreach (int count in syllables)
            {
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

            if (symbols == null || symbols.Length == 0)
                return answer;

            texts = new string[symbols.Length];

            if (words == null)
                words = new string[symbols.Length][];

            if (words.Length != symbols.Length)
                Array.Resize(ref words, symbols.Length);

            for (int i = 0; i < symbols.Length; i++)
            {
                texts[i] = RestoreText(symbols[i]);

                string[] articleWords = GetWords(texts[i]);

                if (articleWords == null)
                    articleWords = new string[0];

                articleWords = articleWords
                    .Select(w => w.ToLowerInvariant())
                    .Distinct()
                    .ToArray();

                string[] oldWords = words[i];

                if (oldWords == null)
                    oldWords = new string[0];

                oldWords = oldWords
                    .Select(w => w.ToLowerInvariant())
                    .Distinct()
                    .ToArray();

                string[] newWords = articleWords
                    .Except(oldWords)
                    .ToArray();

                answer += newWords.Length;

                words[i] = oldWords
                    .Concat(newWords)
                    .ToArray();
            }

            // end

            return answer;
        }
    }
}
