using System;

namespace Lab6
{
    
    
    public class Blue
    {
        char[] punc = { '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/' };
        public string[] GetWords (string text)
        {
            string[] words = text.Split().Select(x => x.Trim(punc)).Where(x => x != "" && x.All(let => char.IsLetter(let) || "-\'".Contains(let))).ToArray();
            return words;
        }
        public string[] GetNumbers(string text)
        {
            string[] numbers = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim(punc)).Where(x => x.Any(let => char.IsDigit(let)) && x.All(let => char.IsDigit(let) || "-,".Contains(let))).ToArray();
            return numbers;
        }
        public int Parse(string text)
        {
            bool isNegativ = text[0] == '-' ;
            int number = 0;
            text = text.Split(',')[0];
            if (isNegativ)
            {
                text = text.Substring(1);

            }
            for (int i = 0; i < text.Length; i++)
            {
                
                number = number * 10 + (text[i] - '0');

            }
            if (isNegativ)
            {
                number = (-1) * number;
            }
            return number;

        }

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = new string[0];

            // code here
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int[] numbers = words.Select(x => x.Length).ToArray();
            string line = "";
            for (int i = 0;i < words.Length; i++)
            {
                if (line.Length == 0)
                {
                    line = words[i];
                }
                else if (line.Length + words[i].Length + 1 <= lineSize)
                {
                    line = line + ' ' + words[i];
                }
                else
                {
                    Array.Resize(ref answer, answer.Length + 1);
                    answer[answer.Length - 1] = line;
                    line = words[i];
                }
                
            }
            if (line.Length > 0)
            {
                Array.Resize(ref answer, answer.Length + 1);
                answer[answer.Length - 1] = line;
            }

            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;
            char[] endPunc = { '.', '!', '?' };
            // code here
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] trueworlds = words.Select(x =>
            {
                if (x.Contains(sequence))
                {
                    return new string(x.Where(c => endPunc.Contains(c)).ToArray());
                }
                else
                {
                    return x;
                }
            }).Where(x => x != "").ToArray();
            answer = string.Join(" ", trueworlds);
            

            
            
            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;

            // code here
            string[] words = GetWords(text);
            char[] letters = words.Select(x => char.ToLower(x[0])).ToArray();
            char[] clearletters = letters.Distinct().ToArray();
            answer = clearletters.Select(x => {
                int count = letters.Count(y => y == x);
                double pros = (double)count / words.Length;
                return (x, pros);
            
            }).ToArray();
            answer = answer.OrderByDescending(x => x.Item2).ThenBy(x => x.Item1).ToArray(); 
            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;

            // code here
            answer = GetNumbers(text).Select(x => Parse(x)).ToArray().Sum();
           
            // end

            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here

            words = symbols.Select(x =>
            {
                char[] letters = x.Select(y =>
                {
                    if (char.IsLetter(y))
                    {
                        return y;
                    }
                    else
                    {
                        return ' ';
                    }
                }).ToArray();

                return GetWords(new string(letters));

            }).ToArray();

            int[] counts = words.Select(x => x.Length)
                                .OrderBy(x => x)
                                .ToArray();

            int max = counts.Max();
            double median = 0;

            if (counts.Length % 2 == 0)
            {
                median = (counts[counts.Length / 2 - 1] +
                          counts[counts.Length / 2]) / 2.0;
            }
            else
            {
                median = counts[counts.Length / 2];
            }

            answer = max - median;

            // end

            return answer;
        }
    }
}
