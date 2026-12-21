using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)

private const string Punctuation = ",:\";–()[]{}/";

private static bool IsDigitAt(string text, int index)
{
    return index >= 0 && index < text.Length &&
           text[index] >= '0' && text[index] <= '9';
}

private static bool IsNumberBoundary(string text, int index)
{
    if (index < 0 || index >= text.Length)
    {
        return true;
    }

    char symbol = text[index];
    return Punctuation.Contains(symbol) || ".!? \t\r\n".Contains(symbol) ||
           Regex.IsMatch(text.Substring(index, 1), @"\p{Zs}");
}

private static Match[] FindWords(string text)
{
    return Regex.Matches(text, @"\p{L}+([-'`]\p{L}+)*")
        .Where(word => !IsDigitAt(text, word.Index - 1) &&
                       !IsDigitAt(text, word.Index + word.Length))
        .ToArray();
}

public string[] GetWords(string text)
{
    return FindWords(text).Select(word => word.Value).ToArray();
}

public string[] GetNumbers(string text)
{
    string[] numbers = new string[text.Length];
    int count = 0;

    for (int start = 0; start < text.Length; start++)
    {
        if (!IsNumberBoundary(text, start - 1))
        {
            continue;
        }

        if (IsDigitAt(text, start) && IsDigitAt(text, start - 2) &&
            (text[start - 1] == '.' || text[start - 1] == ','))
        {
            continue;
        }

        int end = start;
        if (text[end] == '-' || text[end] == '+')
        {
            end++;
        }

        if (!IsDigitAt(text, end))
        {
            continue;
        }

        while (IsDigitAt(text, end))
        {
            end++;
        }

        if (end < text.Length && (text[end] == '.' || text[end] == ',') &&
            IsDigitAt(text, end + 1))
        {
            end++;
            while (IsDigitAt(text, end))
            {
                end++;
            }
        }

        if (IsNumberBoundary(text, end))
        {
            numbers[count] = text.Substring(start, end - start);
            count++;
        }

        start = end - 1;
    }

    Array.Resize(ref numbers, count);
    return numbers;
}

public int Parse(string text)
{
    text = text.Trim();
    if (text.Length == 0)
    {
        return 0;
    }

    int sign = text[0] == '-' ? -1 : 1;
    int start = text[0] == '-' || text[0] == '+' ? 1 : 0;
    long value = 0;

    for (int i = start; i < text.Length; i++)
    {
        if (text[i] == '.' || text[i] == ',')
        {
            break;
        }

        if (!IsDigitAt(text, i))
        {
            return 0;
        }

        int digit = text[i] - '0';
        value = value * 10 + sign * digit;

        if (value < int.MinValue || value > int.MaxValue)
        {
            return 0;
        }
    }

    return (int)value;
}
        #endregion
        
        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here
            if (lineSize <= 0)
            {
                return answer;
            }

            StringBuilder lines = new StringBuilder();

            foreach (string originalLine in Regex.Split(text, @"\r\n|\r|\n"))
            {
                string line = originalLine.TrimStart(' ').TrimEnd();
                int start = 0;

                while (start < line.Length)
                {
                    if (line[start] == ' ')
                    {
                        start++;
                        continue;
                    }

                    if (line.Length - start <= lineSize)
                    {
                        lines.AppendLine(line.Substring(start));
                        break;
                    }

                    int split = line.LastIndexOf(' ', start + lineSize, lineSize + 1);

                    if (split < start)
                    {
                        return answer;
                    }

                    lines.AppendLine(line.Substring(start, split - start).TrimEnd());
                    start = split + 1;
                }
            }

            answer = lines.ToString().Split(
                new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            
            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;
            
            // code here

            if (sequence.Length == 0)
            {
                return text.TrimEnd();
            }

            StringBuilder result = new StringBuilder();
            int keptFrom = 0;

            foreach (Match word in FindWords(text))
            {
                if (!word.Value.Contains(sequence, StringComparison.Ordinal))
                {
                    continue;
                }

                int start = word.Index;
                int end = start + word.Length;

                while (start > keptFrom && Punctuation.Contains(text[start - 1]))
                {
                    start--;
                }

                while (end < text.Length && Punctuation.Contains(text[end]))
                {
                    end++;
                }

                result.Append(text, keptFrom, start - keptFrom);
                keptFrom = end;
            }

            if (keptFrom == 0)
            {
                return text.TrimEnd();
            }

            result.Append(text, keptFrom, text.Length - keptFrom);
            string cleaned = Regex.Replace(result.ToString(), @"\p{Zs}+", " ");
            string[] parts = Regex.Split(cleaned, @"(\r\n|\r|\n)");

            for (int i = 0; i < parts.Length; i += 2)
            {
                parts[i] = parts[i].Trim(' ');
            }

            answer = string.Concat(parts).TrimEnd();
            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;
            
            // code here

            string[] words = GetWords(text.ToLowerInvariant());

            answer = words
                .GroupBy(word => word[0])
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.Key == 'ё' ? 'е' : group.Key)
                .ThenBy(group => group.Key)
                .Select(group => (group.Key, (double)group.Count() / words.Length))
                .ToArray();
            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;
            
            // code here

            foreach (string number in GetNumbers(text))
            {
                answer += Parse(number);
            }
            // end

            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here

            words = new string[symbols.Length][];

            if (symbols.Length == 0)
            {
                return answer;
            }

            int[] scores = new int[symbols.Length];

            for (int player = 0; player < symbols.Length; player++)
            {
                string pile = new string(symbols[player]);

                words[player] = Regex.Matches(pile, @"\p{L}+")
                    .Select(match => match.Value)
                    .ToArray();
                scores[player] = words[player].Length;
            }

            Array.Sort(scores);

            int middle = scores.Length / 2;
            double median = scores[middle];

            if (scores.Length % 2 == 0)
            {
                median = (scores[middle - 1] + (double)scores[middle]) / 2;
            }

            answer = scores[scores.Length - 1] - median;
            // end
            
            return answer;
        }
    }
}