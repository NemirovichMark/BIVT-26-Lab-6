using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;
namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)
private string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new string[0];
            }

            string[] tempWords = new string[text.Length];
            int count = 0;
            StringBuilder currentWord = new StringBuilder();
            bool hasDigit = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (char.IsLetter(c) || c == '-' || c == '\'' || c == '`')
                {
                    currentWord.Append(c);
                }
                else if (char.IsDigit(c))
                {
                    hasDigit = true;
                    currentWord.Append(c);
                }
                else if (currentWord.Length > 0)
                {
                    if (!hasDigit)
                    {
                        string word = currentWord.ToString().Trim('-', '\'', '`');
                        if (word.Length > 0)
                        {
                            tempWords[count++] = word;
                        }
                    }
                    currentWord.Clear();
                    hasDigit = false;
                }
            }

            if (currentWord.Length > 0 && !hasDigit)
            {
                string word = currentWord.ToString().Trim('-', '\'', '`');
                if (word.Length > 0)
                {
                    tempWords[count++] = word;
                }
            }

            string[] words = new string[count];
            for (int i = 0; i < count; i++)
            {
                words[i] = tempWords[i];
            }

            return words;
        }
        
        public string[] GetNumbers(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new string[0];
            }

            string[] tempNumbers = new string[text.Length];
            int count = 0;
            StringBuilder current = new StringBuilder();
            bool hasDigits = false;
            bool hasSeparator = false;
            bool hasLetters = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (char.IsDigit(c))
                {
                    current.Append(c);
                    hasDigits = true;
                }
                else if (char.IsLetter(c))
                {
                    hasLetters = true;
                    current.Append(c);
                }
                else if (c == '-' && current.Length == 0 && i + 1 < text.Length && char.IsDigit(text[i + 1]))
                {
                    current.Append(c);
                }
                else if ((c == '.' || c == ',') && hasDigits && !hasSeparator && !hasLetters && i + 1 < text.Length && char.IsDigit(text[i + 1]))
                {
                    current.Append(c);
                    hasSeparator = true;
                }
                else
                {
                    if (hasDigits && !hasLetters)
                    {
                        tempNumbers[count++] = current.ToString();
                    }
                    current.Clear();
                    hasDigits = false;
                    hasSeparator = false;
                    hasLetters = false;
                }
            }
            

            if (hasDigits && !hasLetters)
            {
                tempNumbers[count++] = current.ToString();
            }

            string[] numbers = new string[count];
            for (int i = 0; i < count; i++)
            {
                numbers[i] = tempNumbers[i];
            }

            return numbers;
        }
        
        public int Parse(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }

            int result = 0;
            int sign = 1;
            int start = 0;

            if (text[0] == '-')
            {
                sign = -1;
                start = 1;
            }
            else if (text[0] == '+')
            {
                start = 1;
            }

            for (int i = start; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '.' || c == ',')
                {
                    break;
                }
                if (c >= '0' && c <= '9')
                {
                    result = result * 10 + (c - '0');
                }
            }
            return result * sign;
            
        }
        private static bool IsWordChar(char c)
        {
            return char.IsLetter(c);
        }

        private static string[] BuildWords(char[] pile)
        {
            if (pile == null || pile.Length == 0)
            {
                return new string[0];
            }

            string[] temp = new string[pile.Length];
            int count = 0;
            StringBuilder word = new StringBuilder();

            for (int i = 0; i < pile.Length; i++)
            {
                if (IsWordChar(pile[i]))
                {
                    word.Append(pile[i]);
                }
                else if (word.Length > 0)
                {
                    temp[count++] = word.ToString();
                    word.Clear();
                }
            }

            if (word.Length > 0)
            {
                temp[count++] = word.ToString();
            }
            string[] result = new string[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = temp[i];
            }

            return result;
        }

        private static double Median(int[] values)
        {
            if (values == null || values.Length == 0) return 0;

            int[] sorted = (int[])values.Clone();
            Array.Sort(sorted);

            int n = sorted.Length;
            if (n % 2 == 1) return sorted[n / 2];
            return (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
        }

        #endregion
        
        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here
            if (string.IsNullOrEmpty(text) || lineSize <= 0)
            {
                return new string[0];
            }

            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                return new string[0];
            }

            string[] tempLines = new string[words.Length];
            int lineCount = 0;
            StringBuilder currentLine = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i];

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
            {
                tempLines[lineCount++] = currentLine.ToString();
            }

            answer = new string[lineCount];
            for (int i = 0; i < lineCount; i++)
            {
                answer[i] = tempLines[i];
            }
            
            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;
            
            // code here
            if (string.IsNullOrEmpty(text))
                return null;

            if (string.IsNullOrEmpty(sequence))
                return text.Trim();

            string[] chunks = Regex.Split(text, @"(\s+)");
            StringBuilder builder = new StringBuilder();
            bool keepSpaceBeforeEndMark = false;

            for (int chunkIndex = 0; chunkIndex < chunks.Length; chunkIndex++)
            {
                string chunk = chunks[chunkIndex];
                if (string.IsNullOrEmpty(chunk))
                    continue;

                if (char.IsWhiteSpace(chunk[0]))
                {
                    if (builder.Length > 0 && builder[builder.Length - 1] != ' ')
                        builder.Append(' ');
                    continue;
                }

                string wordBody = Regex.Replace(chunk, @"^[^\p{L}\p{N}]+|[^\p{L}\p{N}]+$", "");
                bool hasLetters = Regex.IsMatch(wordBody, @"[\p{L}]");

                if (hasLetters && wordBody.Contains(sequence, StringComparison.Ordinal))
                {
                    char? lastEndMark = null;
                    foreach (char symbol in chunk)
                    {
                        if (symbol == '.' || symbol == '!' || symbol == '?')
                            lastEndMark = symbol;
                    }

                    if (builder.Length > 0 && builder[builder.Length - 1] == ' ')
                        builder.Length--;

                    if (lastEndMark.HasValue)
                    {
                        if (builder.Length > 0)
                            builder.Append(' ');
                        builder.Append(lastEndMark.Value);
                        keepSpaceBeforeEndMark = true;
                    }
                    continue;
                }

                if (builder.Length > 0 && builder[builder.Length - 1] != ' ')
                    builder.Append(' ');
                builder.Append(chunk);
            }

            string cleaned = builder.ToString().Trim();
            if (!keepSpaceBeforeEndMark)
                cleaned = Regex.Replace(cleaned, @"\s+([.!?])", "$1");

            answer = cleaned;
            
            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;
            
            // code here
            string[] words = GetWords(text);
            if (words.Length == 0)
                return Array.Empty<(char, double)>();

            char[] firstLetters = words
                .Where(w => w.Length > 0 && char.IsLetter(w[0]))
                .Select(w => char.ToLower(w[0]))
                .ToArray();

            if (firstLetters.Length == 0)
                return Array.Empty<(char, double)>();

            double total = firstLetters.Length;

            answer = firstLetters
                .GroupBy(c => c)
                .Select(g => (Letter: g.Key, Frequency: g.Count() / total))
                .OrderByDescending(x => x.Frequency)
                .ThenBy(x => x.Letter)
                .ToArray();
            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;
            
            // code here
            string[] numbers = GetNumbers(text);

            for (int i = 0; i < numbers.Length; i++)
            {
                answer += Parse(numbers[i]);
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
            int[] results = new int[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                words[i] = BuildWords(symbols[i]);
                results[i] = words[i].Length;
            }

            int winner = results.Max();
            answer = winner - Median(results);
            
            // end
            
            return answer;
        }
    }
}