using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)


        #endregion
        public static string Reverse(string text, int start, int end)
        {
            StringBuilder answer = new StringBuilder();
            StringBuilder newText = new StringBuilder(text);
            for (int i = 0; i <= end-start; i++)
            {
                answer.Append(text[end - i]);
            }
            for(int i = 0; i <answer.Length; i++)
            {
                newText[start + i] = answer[i]; 
            }
            //Console.WriteLine(answer);
            return newText.ToString();
        }
        static string AddSpaces(string input, int lineSize)
        {
            var words = input.Split(' ');

            int letters = words.Sum(w => w.Length);
            int gaps = words.Length - 1;

            int spaces = lineSize - letters;

            int minSpaces = spaces / gaps;
            int extraSpaces = spaces % gaps;

            var result = new StringBuilder();

            result.Append(words.Select((word, index) =>word + (index < gaps ? new string(' ', minSpaces + (index < extraSpaces ? 1 : 0)): "")).Aggregate((a, b) => a + b));

            return result.ToString();
        }
        public static char[] GetUnmatchedCodes(string text, int n)
        {
            return Enumerable.Range(32, 95)
                .Select(code => (char)code)
                .Where(ch => !text.Contains(ch))
                .Take(n)
                .ToArray();
        }
        public string[] GetWords(string text)
        {
            var matches = Regex.Matches(text, @"(?<!\d|\p{L})[\p{L}\-\']+(?!\d|\p{L})");
            var wordsList = new string[matches.Count];
            for (int k = 0; k < matches.Count; k++)
            {
                wordsList[k] = matches[k].Value;
            }
            return wordsList;
        }

        public string Task1(string text)
        {
            // code here
            string pattern = @"\b[\p{L}]+(?:['-][\p{L}]+)*\b";
            Regex regex = new Regex(pattern);
            MatchCollection matches = regex.Matches(text);
            foreach (Match match in matches)
            {
                text = Reverse(text, match.Index, match.Index + match.Length - 1);
            }
            // end
            return text;
        }
        public string[] Task2(string text, int lineSize)
        {
  

            // code here
            string[] words = text.Split(' ');
            var lines = new StringBuilder();
            var currentLine = new StringBuilder();

            int length = 0;
            int wordCount = 0;

            foreach (var word in words)
            {
                if (length + word.Length + wordCount > lineSize)
                {
                    string line = currentLine.ToString();

                    if (wordCount > 1)
                        line = AddSpaces(line, lineSize);

                    lines.AppendLine(line);

                    currentLine.Clear();
                    length = 0;
                    wordCount = 0;
                }

                if (wordCount > 0)
                    currentLine.Append(' ');

                currentLine.Append(word);

                length += word.Length;
                wordCount++;
            }

            if (wordCount > 0)
            {
                lines.Append(currentLine);
            }

            return lines.ToString().Split(Environment.NewLine);


            // end
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            if (string.IsNullOrEmpty(text) || n <= 0)
            {
                table = Array.Empty<(string, char)>();
                return text;
            }

            string[] topPairs = Enumerable.Range(0, text.Length - 1).Where(i => char.IsLetter(text[i]) && char.IsLetter(text[i + 1])).Select(i => (Pair: text.Substring(i, 2), Index: i)).GroupBy(x => x.Pair).OrderByDescending(g => g.Count()).ThenBy(g => g.Min(x => x.Index)).Take(n).Select(g => g.Key).ToArray();

            char[] codes = GetUnmatchedCodes(text, topPairs.Length);
            table = topPairs.Zip(codes, (pair, code) => (pair, code)).ToArray();

            var sb = new StringBuilder(text);
            foreach (var (pair, code) in table)
            {
                sb.Replace(pair, code.ToString());
            }

            return sb.ToString();
        }

        public int[,] Task4(string text)
        {
            var words = GetWords(text);
            int[,] counts = new int[20, 2];

            foreach (var word in words)
            {
                int syllables = Regex.Count(word, @"[AEIOUYaeiouyАЕЁИОУЭЮЯЫёуеыаоэяию]");
                if (syllables == 0)
                    counts[0, 1]++;
                else
                    counts[syllables - 1, 1]++;
            }

            int rowsCount = 0;
            for (int idx = 0; idx < 20; idx++)
            {
                if (counts[idx, 1] != 0)
                    rowsCount = idx + 1;
            }

            int[,] result = new int[rowsCount, 2];
            for (int j = 0; j < rowsCount; j++)
            {
                result[j, 0] = j + 1;
                result[j, 1] = counts[j, 1];
            }

            return result;
        }
        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int addedCount = 0;
            texts = new string[symbols.Length];
            string[][] parsedWords = new string[symbols.Length][];

            for (int idx = 0; idx < symbols.Length; idx++)
            {
                string currentText = string.Concat(symbols[idx]);

                texts[idx] = Regex.Replace(currentText, @"(?<=[.!?]) ", "\r\n");

                parsedWords[idx] = GetWords(currentText.ToLower());

                var existing = new HashSet<string>(words[idx]);

                foreach (var word in parsedWords[idx])
                {
                    if (existing.Add(word))
                    {
                        addedCount++;
                    }
                }
                words[idx] = existing.ToArray();
            }

            return addedCount;
        }
    }
}
