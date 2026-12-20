using System;
using System.Diagnostics.Metrics;
using System.Diagnostics.Tracing;
using System.Runtime.Serialization.Formatters;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab6
{

    public class Blue
    {
        #region  place for your methods (3+)
        public string[] getWords(string text)
        {
            string[] answer = null;

            // code here
            char[] chars = new char[] { '–', '!', '.', '?', ' ', ',', ':', '\"', ';', '-', '(', ')', '[', ']', '{', '}', '/' };
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == ' ' || chars.Contains(text[i]))
                {
                    continue;
                }
                int start = i;
                while (i < text.Length && text[i] != ' ')
                {
                    i++;
                }
                int length = i - start;
                string word = text.Substring(start, length);
                if (word.Any(char.IsDigit))
                {
                    continue;
                }
                Array.Resize(ref answer, answer == null ? 1 : answer.Length + 1);
                answer[answer.Length - 1] = word;
            }

            // end

            return answer;
        }
        public string[] getNumbers(string text)
        {
            string[] answer = null;

            // code here
            char[] chars = new char[] { '–', '-', '.', ',' };
            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsDigit(text[i]) && !chars.Contains(text[i]))
                {
                    continue;
                }
                int start = i;
                while (i < text.Length && text[i] != ' ')
                {
                    i++;
                }
                int length = i - start;
                string dijits = text.Substring(start, length);
                if (dijits.Any(char.IsLetter))
                {
                    continue;
                }
                Array.Resize(ref answer, answer == null ? 1 : answer.Length + 1);
                answer[answer.Length - 1] = dijits;
            }

            // end

            return answer;
        }
        public int Parse(string text)
        {
            int number = 0;

            // code here
            char[] chars = new char[] { '.', ',' };
            int decs = 1;
            for (int i = text.Length - 1; i >= 0; i--)
            {
                if (chars.Contains(text[i]))
                {
                    number = 0;
                    decs = 1;
                }
                if (!char.IsDigit(text[i]))
                {
                    continue;
                }
                int digit = text[i] - '0';
                number += digit * decs;
                decs *= 10;
            }

            if (text[0] == '-' || text[0] == '-')
            {
                number = -1 * number;
            }

            // end

            return number;
        }
        #endregion

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            while (text.Length >= lineSize)
            {
                string line = text.Substring(0, lineSize);
                if (text[lineSize] != ' ')
                {
                    int lastspace = line.LastIndexOf(' ');

                    if (lastspace >= 0)
                    {
                        line = line.Substring(0, lastspace);
                    }
                }
                text = text.Substring(line.Length, text.Length - line.Length).Trim();
                Array.Resize(ref answer, answer == null ? 1 : answer.Length + 1);
                answer[answer.Length - 1] = line;
            }
            if (text.Length > 0)
            {
                Array.Resize(ref answer, answer == null ? 1 : answer.Length + 1);
                answer[answer.Length - 1] = text;
            }




            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;

            // code here

            while (text.Contains(sequence))
            {
                char[] charsends = new char[] { '.', '!', '?' };
                int index = text.IndexOf(sequence);
                int length = sequence.Length;
                int startindex = 0;
                for (int i = index; i >= 0; i--)
                {
                    if (text[i] == ' ')
                    {
                        startindex = i + 1;
                        break;
                    }

                }
                for (int j = index + length; j < text.Length; j++)
                {
                    if (text[j] == ' ' || charsends.Contains(text[j]))
                    {

                        length = j - startindex;
                        break;

                    }
                }
                text = text.Remove(startindex, length).Trim();
                text = text.Replace("  ", " ");
            }
            answer = text;

            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;

            // code here
            string[] words = getWords(text);
            Array.Resize(ref answer, answer == null ? 1 : answer.Length + 1);
            answer[answer.Length - 1] = (char.ToLower(words[0][0]), 0);
            foreach (string word in words)
            {
                var letter = char.ToLower(word[0]);
                int index = Array.FindIndex(answer, x => x.Item1 == letter);
                if (index != -1)
                {
                    answer[index].Item2 += 1;
                }
                else
                {
                    Array.Resize(ref answer, answer == null ? 1 : answer.Length + 1);
                    answer[answer.Length - 1] = (letter, 1);
                }

            }
            answer = answer.Select(x => (x.Item1, x.Item2 / words.Length)).OrderByDescending(x => x.Item2).ThenBy(x => x.Item1).ToArray();

            // end

            return answer;

        }
        public int Task4(string text)
        {
            int answer = 0;

            // code here
            string[] digits = getNumbers(text);
            if (digits == null || digits.Length == 0)
            {
                return answer;
            }
            foreach (string digit in digits)
            {
                int number = Parse(digit);
                answer += number;
            }
            // end

            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = new string[symbols.Length][];

            // code here

            int[] results = new int[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                string[] playerWords = new string[symbols[i].Length];
                int count = 0;
                string word = "";

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    if (char.IsLetter(symbols[i][j]))
                    {
                        word += symbols[i][j];
                    }
                    else
                    {
                        if (word.Length > 0)
                        {
                            playerWords[count] = word;
                            count++;
                            word = "";
                        }
                    }
                }

                if (word.Length > 0)
                {
                    playerWords[count] = word;
                    count++;
                }

                words[i] = new string[count];

                for (int j = 0; j < count; j++)
                {
                    words[i][j] = playerWords[j];
                }

                results[i] = count;
            }

            Array.Sort(results);

            double median;

            if (results.Length % 2 == 0)
            {
                median = (results[results.Length / 2 - 1] +
                          results[results.Length / 2]) / 2.0;
            }
            else
            {
                median = results[results.Length / 2];
            }

            answer = results[results.Length - 1] - median;

            // end

            return answer;
        }


    }
}