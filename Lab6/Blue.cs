using System;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)


        #endregion
        
        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here
            if (string.IsNullOrWhiteSpace(text) || lineSize <= 0) return null;

            string[] words = text.Split(new char[] { ' ', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries);
            if (words.Any(word => word.Length > lineSize)) return null;

            var lines = new System.Collections.Generic.List<string>();
            string line = "";
            foreach (string word in words)
            {
                if (line.Length == 0)
                    line = word;
                else if (line.Length + 1 + word.Length <= lineSize)
                    line += " " + word;
                else
                {
                    lines.Add(line);
                    line = word;
                }
            }
            lines.Add(line);
            answer = lines.ToArray();
            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;
            
            // code here
            char[] punctuations =
            {
                ' ', '.', '!', '?', ',', ':', '"', ';', '–', '(', ')',
                '[', ']', '{', '}', '/', '\r', '\n', '\t'
            };

            bool IsWord(string word)
            {
                return word.Any(c => char.IsLetter(c)) &&
                       word.All(c => char.IsLetter(c) || c == '-' || c == '\'');
            }

            if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(sequence))
                return null;

            string signs = ",:\";–()[]{}/";
            answer = text;
            int i = answer.Length - 1;

            while (i >= 0)
            {
                if (punctuations.Contains(answer[i]))
                {
                    i--;
                    continue;
                }

                int end = i + 1;
                while (i >= 0 && !punctuations.Contains(answer[i])) i--;
                int start = i + 1;
                string word = answer.Substring(start, end - start);
                if (!IsWord(word) || !word.Contains(sequence)) continue;

                while (start > 0 && signs.Contains(answer[start - 1])) start--;
                while (end < answer.Length && signs.Contains(answer[end])) end++;

                if (end < answer.Length && ".!?".Contains(answer[end]))
                    while (start > 0 && answer[start - 1] == ' ') start--;

                bool needSpace = start > 0 && end < answer.Length &&
                    !punctuations.Contains(answer[start - 1]) && !punctuations.Contains(answer[end]);
                answer = answer.Remove(start, end - start);
                if (needSpace) answer = answer.Insert(start, " ");
                i = start - 1;
            }

            answer = string.Join(" ", answer.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            answer = answer.Trim();
            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;
            
            // code here
            char[] punctuations =
            {
                ' ', '.', '!', '?', ',', ':', '"', ';', '–', '(', ')',
                '[', ']', '{', '}', '/', '\r', '\n', '\t'
            };

            bool IsWord(string word)
            {
                return word.Any(c => char.IsLetter(c)) &&
                       word.All(c => char.IsLetter(c) || c == '-' || c == '\'');
            }

            string[] GetWords(string text)
            {
                if (string.IsNullOrWhiteSpace(text)) return null;

                string[] words = text.Split(punctuations, StringSplitOptions.RemoveEmptyEntries)
                    .Where(word => IsWord(word))
                    .Select(word => word.Trim('-', '\''))
                    .ToArray();

                if (words.Length == 0) return null;
                return words;
            }

            string[] words = GetWords(text);
            if (words == null) return null;

            answer = words
                .Select(word => char.ToLowerInvariant(word[0]))
                .GroupBy(letter => letter)
                .Select(group => (group.Key, (double)group.Count() / words.Length))
                .OrderByDescending(pair => pair.Item2)
                .ThenBy(pair => pair.Item1 == 'ё' ? 'е' : pair.Item1)
                .ThenBy(pair => pair.Item1)
                .ToArray();
            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;
            
            // code here
            char[] punctuations =
            {
                ' ', '.', '!', '?', ',', ':', '"', ';', '–', '(', ')',
                '[', ']', '{', '}', '/', '\r', '\n', '\t'
            };

            string[] GetNumbers(string text)
            {
                if (string.IsNullOrWhiteSpace(text)) return null;

                var numbers = new System.Collections.Generic.List<string>();
                int i = 0;
                while (i < text.Length)
                {
                    if (punctuations.Contains(text[i]))
                    {
                        i++;
                        continue;
                    }

                    int start = i;
                    if (text[i] == '-') i++;
                    int firstDigit = i;
                    while (i < text.Length && char.IsDigit(text[i])) i++;
                    bool hasDigits = i > firstDigit;
                    
                    if (hasDigits && i + 1 < text.Length &&
                        (text[i] == '.' || text[i] == ',') && char.IsDigit(text[i + 1]))
                    {
                        i++;
                        while (i < text.Length && char.IsDigit(text[i])) i++;
                    }

                    if (hasDigits && (i == text.Length || punctuations.Contains(text[i])))
                        numbers.Add(text.Substring(start, i - start));

                    while (i < text.Length && !punctuations.Contains(text[i])) i++;
                }

                if (numbers.Count == 0) return null;
                return numbers.ToArray();
            }

            int Parse(string text)
            {
                if (string.IsNullOrEmpty(text)) return 0;

                int sign = text[0] == '-' ? -1 : 1;
                int start = sign == -1 ? 1 : 0;
                long number = 0;
                bool fraction = false;

                for (int i = start; i < text.Length; i++)
                {
                    if (text[i] == '.' || text[i] == ',')
                    {
                        if (fraction || i == start || i == text.Length - 1) return 0;
                        fraction = true;
                        continue;
                    }

                    if (!char.IsDigit(text[i])) return 0;
                    if (fraction) continue;

                    int digit = (int)char.GetNumericValue(text[i]);
                    number = number * 10 + digit;
                    if (number * sign < int.MinValue || number * sign > int.MaxValue) return 0;
                }
                return (int)(number * sign);
            }

            string[] numbers = GetNumbers(text);
            if (numbers == null) return 0;

            long sum = 0;
            foreach (string number in numbers)
                sum += Parse(number);

            if (sum < int.MinValue || sum > int.MaxValue) return 0;
            answer = (int)sum;
            // end

            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here
            if (symbols == null || symbols.Length == 0) return 0;

            words = new string[symbols.Length][];
            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null)
                {
                    words[i] = new string[0];
                    continue;
                }

                char[] letters = symbols[i]
                    .Select(c => char.IsLetter(c) ? c : ' ')
                    .ToArray();

                words[i] = new string(letters).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            }

            
            int[] scores = words.Select(array => array.Length).OrderBy(score => score).ToArray();
            int middle = scores.Length / 2;
            double median;
            if (scores.Length % 2 == 1)
                median = scores[middle];
            else
                median = (scores[middle - 1] + scores[middle]) / 2.0;

            answer = scores[scores.Length - 1] - median;
            // end
            
            return answer;
        }
    }
}
