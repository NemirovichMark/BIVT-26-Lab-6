using System;
using System.Reflection;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)

        public static char[] nonseparators = { '\'', '-' };
        public static string Reverse(string text, int start, int end)
        {
            int n = text.Length;
            if (start > end) (start, end) = (end, start);
            if (start < 0 || end >= n) return null;

            char[] charArr = new char[n];

            for (int i = 0; i < n; i++)
            {
                charArr[i] = text[i];
            }

            for (int i = start; i <= (end - start) / 2 + start; i++)
            {
                (charArr[i], charArr[end - i]) = (charArr[end - i], charArr[i]);
            }

            string textOut = new string(charArr);

            return textOut;
        }
        public static string AddSpaces(string input, int lineSize)
        {
            if (lineSize < input.Length) return input;
            string[] words = input.Split();

            if (words.Length < 2) return input;

            int spaces = lineSize - input.Length;

            int index = 0;
            while (spaces > 0)
            {
                words[index] = words[index] + " ";
                spaces--;
                index++;
                if (index >= words.Length - 1)
                {
                    index = 0;
                }
            }

            return string.Join(" ", words);
        }
        public static string[] GetWords(string text)
        {
            string[] result = GetAllElements(text)
                .Where(x => x.All(y => char.IsLetter(y) || y == '\'' || y == '-'))
                .ToArray();

            return result;
        }

        public static string[] GetAllElements(string text)
        {
            string[] words = text.Split();

            char[] separators = new char[] { '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/', '\\' };

            string[] result = words.Select(x => x.Trim(separators))
                .Where(x => !string.IsNullOrEmpty(x))
                .ToArray();

            return result;
        }

        public static char[] GetUnmatchedCodes(string text, int n)
        {
            if (n > 126 - 31) return null;

            char[] uniqueChars = new char[96];
            char[] output = new char[n];

            for (int i = 32; i < 127; i++)
            {
                uniqueChars[i - 32] = Convert.ToChar(i);
            }

            uniqueChars = uniqueChars
                .Concat(text.ToCharArray())
                .GroupBy(x => x)
                .Where(x => x.Count() == 1 && x.Key <= 126)
                .Select(x => x.Key)
                .ToArray();

            if (uniqueChars.Length < n) return null;

            Array.Copy(uniqueChars, output, n);

            return output;
        }

        public static string[] GetMostCommonPairs(string text, int n)
        {
            string[] result = null;
            string words = string.Join(" ", GetAllElements(text));
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < words.Length - 1; i++)
            {
                if (!nonseparators.Contains(words[i + 1]) && words[i + 1] != ' ')
                    sb.Append(words[i]).Append(words[i + 1]).Append(' ');
                else
                    i++;
            }

            result = sb.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            result = result
                .Where(x => x.All(y => char.IsLetter(y)))
                .GroupBy(x => x)
                .OrderByDescending(x => x.Count())
                .Take(n)
                .Select(x => x.Key)
                .ToArray();

            return result;
        }



        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here

            char[] separators = new char[] { ' ', '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/', '\\' };

            string[] words = GetAllElements(text);

            for (int i = 0; i < words.Length; i++)
            {
                if (Char.IsLetter(words[i][0]))
                    words[i] = Reverse(words[i] , 0, words[i].Length - 1);
            }

            StringBuilder sb = new StringBuilder();

            for (int i = 0, textI = 0; textI < text.Length;)
            {
                if (separators.Contains(text[textI]))
                {
                    sb.Append(text[textI]);
                    textI++;
                }
                else
                {
                    sb.Append(words[i]);
                    textI += words[i].Length;
                    i++;
                }

            }

            answer = sb.ToString();

            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here

            string[] words = text.Split();
            StringBuilder sb = new StringBuilder();

            int count = 0;

            for (int i = 0; i < words.Length; i++)
            {
                count += words[i].Length + 1;
                if (count - 1 > lineSize)
                {
                    sb.AppendLine();

                    if (words[i].Length > lineSize)
                        sb.Append(words[i] + " ");
                    else
                    {
                        count = 0;
                        i--;
                    }
                }
                else
                    sb.Append(words[i] + " ");
            }

            answer = sb.ToString().Split('\n');
            for (int i = 0; i < answer.Length; i++)
            {
                answer[i] = answer[i].Trim();
            }
            for (int i = 0; i < answer.Length - 1; i++)
            {
                answer[i] = AddSpaces(answer[i], lineSize);
            }

            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here

            answer = text;

            char[] codes = GetUnmatchedCodes(text, n);
            string[] pairs = GetMostCommonPairs(text, n);
            table = new (string, char)[codes.Length];

            for (int i  = 0; i < codes.Length; i++)
            {
                table[i].Item1 = pairs[i];
                table[i].Item2 = codes[i];
            }

            for (int i = 0; i < codes.Length; i++)
                answer = answer.Replace(pairs[i], codes[i].ToString());

            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here

            int maxSyllabes = 1;

            char[] Syllabes = { 'А', 'Е', 'Ё', 'И', 'О', 'У', 'Ы', 'Э', 'Ю', 'Я', 'A', 'E', 'Y', 'U', 'O', 'I' };

            string[] words = GetWords(text);

            for (int i = 0; i < words.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < words[i].Length; j++)
                {
                    if (Syllabes.Contains(Char.ToUpper(words[i][j])))
                    {
                        count++;
                    }
                }
                maxSyllabes = Math.Max(maxSyllabes, count);
            }

            answer = new int[maxSyllabes, 2];

            for (int i = 0; i < answer.GetLength(0); i++)
                answer[i, 0] = i + 1;

            for (int i = 0; i < words.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < words[i].Length; j++)
                {
                    if (Syllabes.Contains(Char.ToUpper(words[i][j])))
                    {
                        count++;
                    }
                }
                if (count == 0)
                    count = 1;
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

            char[] ends = { '.', '!', '?' };
            texts = new string[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                StringBuilder stringBuilder = new StringBuilder();
                for (int j = 0; j < symbols[i].Length - 1; j++)
                {
                    stringBuilder.Append(symbols[i][j]);
                    if (ends.Contains(symbols[i][j]) && symbols[i][j+1] == ' ')
                    {
                        stringBuilder.Append(Environment.NewLine);
                        j++;
                    }
                }
                stringBuilder.Append(symbols[i][symbols[i].Length - 1]);
                texts[i] = stringBuilder.ToString();
            }

            answer = answer - words.Sum(x => x.Length);

            for (int i = 0; i < words.Length; i++) 
                words[i] = words[i]
                    .Union(GetWords(texts[i].ToLower()))
                    .ToArray();

            answer = answer + words.Sum(x => x.Length);

            // end

            return answer;
        }
    }
}