using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Blue
    {
        public string[] GetWords(string text)
        {
            if(string.IsNullOrEmpty(text))
            {
                return new string[0];
            }
            MatchCollection matches = Regex.Matches(text, @"(?<![\p{L}\d'-])[\p{L}-']+(?![\p{L}\d'-])");
            return matches.Select(m => m.Value).Where(w => w.Any(char.IsLetter)).ToArray();
        }
        
        public string[] GetNumbers(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new string[0];
            }
            MatchCollection matches = Regex.Matches(text, @"(?<![\p{L}\d])-?\d+(?:[.,]\d+)?(?![\p{L}\d])");
            return matches.Select(m => m.Value).ToArray();

        }
        public int Parse(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }
            int index = 0;
            int sign = 1;
            if (text[0] == '-')
            {
                sign = -1;
                index++;
            }
            else if (text[0] == '+')
            {
                index++;
            }

            int result = 0;
            while (index < text.Length)
            {
                char c = text[index];
                if (c == '.' || c == ',')
                    break;

                if (c >= '0' && c <= '9')
                {
                    result = result * 10 + (c - '0');
                }
                index++;
            }

            return result * sign;
        }

        private string[] ExtractPlayerWords(char[] playerSymbols)
        {
            if (playerSymbols == null || playerSymbols.Length == 0)
                return new string[0];

            string[] tempWords = new string[playerSymbols.Length / 2 + 1];
            int wordCount = 0;
            StringBuilder currentWord = new StringBuilder();

            foreach (char ch in playerSymbols)
            {
                if (char.IsLetter(ch))
                {
                    currentWord.Append(ch);
                }
                else
                {
                    if (currentWord.Length > 0)
                    {
                        tempWords[wordCount++] = currentWord.ToString();
                        currentWord.Clear();
                    }
                }
            }

            if (currentWord.Length > 0)
            {
                tempWords[wordCount++] = currentWord.ToString();
            }

            Array.Resize(ref tempWords, wordCount);
            return tempWords;

        }





        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            if (string.IsNullOrEmpty(text) || lineSize <= 0)
                return new string[0];
            char[] separators = text.Where(char.IsSeparator).Distinct().ToArray();
            if (separators.Length == 0)
                separators = new char[] { ' ' };

            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            string[] tempLines = new string[words.Length];
            int lineCount = 0;
            StringBuilder currentLine = new StringBuilder();

            foreach (string word in words)
            {
                if (currentLine.Length == 0)
                {
                    currentLine.Append(word);
                }
                else if (currentLine.Length + 1 + word.Length <= lineSize)
                {
                    currentLine.Append(' ').Append(word);
                }
                else
                {
                    tempLines[lineCount++] = currentLine.ToString();
                    currentLine.Clear();
                    currentLine.Append(word);
                }
            }

            if (currentLine.Length > 0)
                tempLines[lineCount++] = currentLine.ToString();

            Array.Resize(ref tempLines, lineCount);
            answer = tempLines;

            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;

            // code here
            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(sequence))
                return text;

            
            string punct = @",:;""–\(\)\[\]\{\}/";
            
            string tokenPattern = $@"[{punct}]*[\p{{L}}-']+[{punct}]*";

            string result = Regex.Replace(text, tokenPattern, match =>
            {
                string token = match.Value;
                string cleanWord = Regex.Match(token, @"[\p{L}-']+").Value;

                if (cleanWord.Contains(sequence, StringComparison.Ordinal))
                    return string.Empty;

                return token;
            });

            
            result = Regex.Replace(result, @" {2,}", " ");
            
            result = Regex.Replace(result, @"^ +", "", RegexOptions.Multiline);
            
            result = result.TrimEnd(' ');

            answer = result;

            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;

            // code here
            string[] words = GetWords(text);
            if (words.Length == 0)
                return new (char, double)[0];

            double totalWords = words.Length;

            answer = words.Select(w => char.ToLower(w[0])).GroupBy(c => c).Select(g => (g.Key, g.Count() / totalWords)).OrderByDescending(pair => pair.Item2).ThenBy(pair => pair.Item1).ToArray();

            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;

            // code here
            string[] numbers = GetNumbers(text);
            foreach (string num in numbers)
            {
                answer += Parse(num);
            }

            // end

            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here
            if (symbols == null || symbols.Length == 0)
            {
                words = new string[0][];
                return 0;
            }

            words = new string[symbols.Length][];
            int[] scores = new int[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                words[i] = ExtractPlayerWords(symbols[i]);
                scores[i] = words[i].Length;
            }

            Array.Sort(scores);

            int winnerScore = scores[scores.Length - 1];
            double medianScore;
            int mid = scores.Length / 2;

            if (scores.Length % 2 == 0)
                medianScore = (scores[mid - 1] + scores[mid]) / 2.0;
            else
                medianScore = scores[mid];

            answer = winnerScore - medianScore;

            // end

            return answer;
        }
    }
}
