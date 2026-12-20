using System;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)
        public string[] GetWords(string text)
        {
            string[] words = new string[text.Length];
            int count = 0;
            int i = 0;

            while (i < text.Length)
            {
                int start = i;
                bool hasLetter = false;
                bool hasDigit = false;

                while (i < text.Length &&
                       (IsWordChar(text[i]) || text[i] == '\'' ||
                        char.IsDigit(text[i])))
                {
                    if (char.IsLetter(text[i]))
                        hasLetter = true;

                    if (char.IsDigit(text[i]))
                        hasDigit = true;

                    i++;
                }

                if (hasLetter && !hasDigit)
                {
                    words[count] = text.Substring(start, i - start);
                    count++;
                }

                i++;
            }

            string[] result = new string[count];
            Array.Copy(words, result, count);

            return result;
        }
        public string[] GetNumbers(string text)
        {
            string[] numbers = new string[text.Length];
            int count = 0;

            for (int i = 0; i < text.Length; i++)
            {
                string number = "";

                if (text[i] == '-' && i + 1 < text.Length &&
                    char.IsDigit(text[i + 1]))
                {
                    number += text[i];
                    i++;
                }

                if (char.IsDigit(text[i]))
                {
                    while (i < text.Length && char.IsDigit(text[i]))
                    {
                        number += text[i];
                        i++;
                    }

                    if (i + 1 < text.Length &&
                        (text[i] == '.' || text[i] == ',') &&
                        char.IsDigit(text[i + 1]))
                    {
                        number += text[i];
                        i++;

                        while (i < text.Length && char.IsDigit(text[i]))
                        {
                            number += text[i];
                            i++;
                        }
                    }

                    if (i == text.Length || !char.IsLetter(text[i]))
                    {
                        numbers[count] = number;
                        count++;
                    }

                    i--;
                }
            }

            string[] result = new string[count];
            Array.Copy(numbers, result, count);

            return result;
        }
        public int Parse(string text)
        {
            int number = 0;
            int sign = 1;
            int start = 0;

            if (text.Length == 0)
            {
                return 0;
            }

            if (text[0] == '-')
            {
                sign = -1;
                start = 1;
            }

            for (int i = start; i < text.Length; i++)
            {
                if (text[i] == '.' || text[i] == ',')
                {
                    break;
                }

                number = number * 10 + (text[i] - '0');
            }

            return number * sign;
        }
        public bool IsWordChar(char symbol)
        {
            return char.IsLetter(symbol) || symbol == '-' || symbol == '`';
        }


        #endregion
        
        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here
            if (lineSize <= 0)
            {
                return new string[0];
            }

            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string[] lines = new string[words.Length];
            int count = 0;
            string line = "";

            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > lineSize)
                {
                    return new string[0];
                }

                if (line.Length == 0)
                {
                    line = words[i];
                }
                else if (line.Length + 1 + words[i].Length <= lineSize)
                {
                    line += " " + words[i];
                }
                else
                {
                    lines[count] = line;
                    count++;
                    line = words[i];
                }
            }

            if (line.Length > 0)
            {
                lines[count] = line;
                count++;
            }

            answer = new string[count];
            Array.Copy(lines, answer, count);
            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;
            
            // code here
            if (sequence.Length == 0)
            {
                return text;
            }

            answer = "";
            int i = 0;

            while (i < text.Length)
            {
                if (IsWordChar(text[i]))
                {
                    string word = "";

                    while (i < text.Length && IsWordChar(text[i]))
                    {
                        word += text[i];
                        i++;
                    }

                    if (word.Contains(sequence))
                    {
                        while (answer.Length > 0 &&
                               char.IsPunctuation(answer[answer.Length - 1]) &&
                               answer[answer.Length - 1] != '.' &&
                               answer[answer.Length - 1] != '!' &&
                               answer[answer.Length - 1] != '?' &&
                               !IsWordChar(answer[answer.Length - 1]))
                        {
                            answer = answer.Remove(answer.Length - 1);
                        }

                        while (i < text.Length &&
                               char.IsPunctuation(text[i]) &&
                               text[i] != '.' &&
                               text[i] != '!' &&
                               text[i] != '?' &&
                               !IsWordChar(text[i]))
                        {
                            i++;
                        }
                    }
                    else
                    {
                        answer += word;
                    }
                }
                else
                {
                    if (text[i] == ' ')
                    {
                        if (answer.Length > 0 && answer[answer.Length - 1] != ' ')
                        {
                            answer += ' ';
                        }
                    }
                    else
                    {
                        answer += text[i];
                    }

                    i++;
                }
            }

            answer = answer.Trim();
            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;
            
            // code here
            string[] words = GetWords(text.ToLower());

            char[] letters = new char[words.Length];
            int[] counts = new int[words.Length];
            int count = 0;

            for (int i = 0; i < words.Length; i++)
            {
                char letter = words[i][0];
                bool exists = false;

                for (int j = 0; j < count; j++)
                {
                    if (letters[j] == letter)
                    {
                        counts[j]++;
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    letters[count] = letter;
                    counts[count] = 1;
                    count++;
                }
            }

            answer = new (char, double)[count];

            for (int i = 0; i < count; i++)
            {
                answer[i] = (letters[i], (double)counts[i] / words.Length);
            }

            for (int i = 0; i < count - 1; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    if (answer[i].Item2 < answer[j].Item2 ||
                        (answer[i].Item2 == answer[j].Item2 &&
                         answer[i].Item1 > answer[j].Item1))
                    {
                        (char, double) temp = answer[i];
                        answer[i] = answer[j];
                        answer[j] = temp;
                    }
                }
            }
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
            words = new string[symbols.Length][];
            int[] results = new int[symbols.Length];

            if (symbols.Length == 0)
            {
                return 0;
            }

            for (int i = 0; i < symbols.Length; i++)
            {
                string[] temp = new string[symbols[i].Length];
                string word = "";
                int count = 0;

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    if (char.IsLetter(symbols[i][j]))
                    {
                        word += symbols[i][j];
                    }
                    else if (word.Length > 0)
                    {
                        temp[count] = word;
                        count++;
                        word = "";
                    }
                }

                if (word.Length > 0)
                {
                    temp[count] = word;
                    count++;
                }

                words[i] = new string[count];
                Array.Copy(temp, words[i], count);

                results[i] = count;
            }

            Array.Sort(results);

            int n = results.Length;
            double median = 0;

            if (n % 2 == 0)
            {
                median = (results[n / 2 - 1] + results[n / 2]) / 2.0;
            }
            else
            {
                median = results[n / 2];
            }

            answer = results[n - 1] - median;
            // end
            
            return answer;
        }
    }
}