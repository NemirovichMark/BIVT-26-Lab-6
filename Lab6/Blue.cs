using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Blue
    {

        private string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            var matches = Regex.Matches(text, @"[\p{L}]+(?:[-'’][\p{L}]+)*");
            var result = new string[matches.Count];
            for (int i = 0; i < matches.Count; i++)
                result[i] = matches[i].Value;
            return result;
        }

        private string[] GetNumbers(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            var matches = Regex.Matches(text, @"(?<!\p{L})-?\d+(?:[.,]\d+)?");
            var result = new string[matches.Count];
            for (int i = 0; i < matches.Count; i++)
                result[i] = matches[i].Value;
            return result;
        }

        private int Parse(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            int i = 0;
            int sign = 1;
            if (text[i] == '-')
            {
                sign = -1;
                i++;
            }

            long value = 0;
            while (i < text.Length && char.IsDigit(text[i]))
            {
                value = value * 10 + (text[i] - '0');
                i++;
            }

            return (int)(sign * value);
        }

        private bool IsSentenceEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }
        
        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here
            if (text == null || lineSize <= 0)
                return Array.Empty<string>();

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var lines = new List<string>();
            var current = new StringBuilder();

            foreach (var word in words)
            {
                if (current.Length == 0)
                {
                    current.Append(word);
                }
                else if (current.Length + 1 + word.Length <= lineSize)
                {
                    current.Append(' ').Append(word);
                }
                else
                {
                    lines.Add(current.ToString());
                    current.Clear();
                    current.Append(word);
                }
            }

            if (current.Length > 0)
                lines.Add(current.ToString());

            answer = lines.ToArray();
            // end

            return answer;
        }

        public string Task2(string text, string sequence)
        {
            string answer = null;
            
            // code here
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            if (string.IsNullOrEmpty(sequence))
                return text.Trim();

            var tokens = Regex.Split(text, @"(\s+)");
            var sb = new StringBuilder();
            bool pendingSentenceEnd = false;

            for (int i = 0; i < tokens.Length; i++)
            {
                string tok = tokens[i];
                if (string.IsNullOrEmpty(tok))
                    continue;

                if (char.IsWhiteSpace(tok[0]))
                {
                    if (sb.Length > 0 && sb[sb.Length - 1] != ' ')
                        sb.Append(' ');
                    continue;
                }

                string core = Regex.Replace(tok, @"^[^\p{L}\p{N}]+|[^\p{L}\p{N}]+$", "");
                bool hasWord = Regex.IsMatch(core, @"[\p{L}]");

                if (hasWord && core.Contains(sequence, StringComparison.Ordinal))
                {
                    char? sentenceEnd = tok.LastOrDefault(IsSentenceEnd);
                    if (sb.Length > 0 && sb[sb.Length - 1] == ' ')
                        sb.Length--;
                
                    if (sentenceEnd.HasValue && sentenceEnd.Value != '\0')
                    {
                        if (sb.Length > 0)
                            sb.Append(' ');
                        sb.Append(sentenceEnd.Value);
                    }
                    continue;
                }

                string cleaned = tok;
                if (pendingSentenceEnd)
                {
                    cleaned = Regex.Replace(cleaned, @"^[^\p{L}\p{N}]+", "");
                    pendingSentenceEnd = false;
                }

                if (cleaned.Length > 0)
                {
                    if (sb.Length > 0 && sb[sb.Length - 1] != ' ')
                        sb.Append(' ');
                    sb.Append(cleaned);
                }
            }

            answer = Regex.Replace(sb.ToString(), @"\s+([.!?])", "$1").Trim();
            // end

            return answer;
        }

        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;
            
            // code here
            var words = GetWords(text);
            if (words.Length == 0)
                return Array.Empty<(char, double)>();

            var counts = new Dictionary<char, int>();
            int total = 0;

            foreach (var w in words)
            {
                char first = char.ToLowerInvariant(w[0]);
                if (!char.IsLetter(first))
                    continue;

                counts[first] = counts.TryGetValue(first, out int c) ? c + 1 : 1;
                total++;
            }

            if (total == 0)
                return Array.Empty<(char, double)>();

            answer = counts
                .Select(kvp => (kvp.Key, (double)kvp.Value / total))
                .OrderByDescending(x => x.Item2)
                .ThenBy(x => x.Key)
                .ToArray();
            // end

            return answer;
        }

        public int Task4(string text)
        {
            int answer = 0;
            
            // code here
            var numbers = GetNumbers(text);
            int sum = 0;
            foreach (var num in numbers)
            {
                sum += Parse(num);
            }
            answer = sum;
            // end

            return answer;
        }

        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here
            if (symbols == null)
            {
                words = Array.Empty<string[]>();
                return 0;
            }

            words = new string[symbols.Length][];
            var scores = new List<double>();

            for (int i = 0; i < symbols.Length; i++)
            {
                string raw = symbols[i] == null ? string.Empty : new string(symbols[i]);
                var matches = Regex.Matches(raw, @"[\p{L}]+");
                var rowWords = new string[matches.Count];
                for (int j = 0; j < matches.Count; j++)
                    rowWords[j] = matches[j].Value;

                words[i] = rowWords;

                int currentLen = 0;
                double playerScore = 0;
                foreach (char ch in raw)
                {
                    if (char.IsLetter(ch))
                    {
                        currentLen++;
                    }
                    else
                    {
                        if (currentLen > 0)
                        {
                            playerScore += currentLen;
                            currentLen = 0;
                        }
                    }
                }
                if (currentLen > 0)
                    playerScore += currentLen;

                scores.Add(playerScore);
            }

            if (scores.Count == 0)
                return 0;

            var sorted = scores.OrderBy(s => s).ToArray();
            double median;
            int n = sorted.Length;
            if (n % 2 == 1)
                median = sorted[n / 2];
            else
                median = (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;

            double maxScore = sorted[n - 1];
            answer = maxScore - median;
            // end
            
            return answer;
        }
    }
}
