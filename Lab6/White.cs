using System.Text.RegularExpressions;

namespace Lab6
{
    public class White
    {
        #region place for your methods (2+)

        private bool IsWord(char symbol)
        {
            return Regex.IsMatch("" + symbol, @"[\p{L}\p{N}]");
        }

        private bool IsLetter(char symbol)
        {
            return Regex.IsMatch("" + symbol, @"\p{L}");
        }

        private bool IsVowel(char symbol)
        {
            string vowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";
            return vowels.IndexOf(symbol) != -1;
        }

        public int ConvertCharToInt(char digit)
        {
            string digits = "0123456789";
            return digits.IndexOf(digit);
        }

        #endregion

        public string[] GetWords(string text)
        {
            string[] parts = text.Split(' ', '\t', '\n');
            string[] words = new string[parts.Length];
            int count = 0;

            for (int i = 0; i < parts.Length; i++)
            {
                string word = parts[i];

                if (Regex.IsMatch(word, @"\p{N}"))
                {
                    continue;
                }

                int start = 0;
                int end = word.Length - 1;

                while (start <= end && !IsWord(word[start]))
                {
                    start++;
                }
                while (end >= start && !IsWord(word[end]))
                {
                    end--;
                }

                if (start <= end)
                {
                    words[count] = word.Substring(start, end - start + 1);
                    count++;
                }
            }

            string[] answer = new string[count];

            for (int i = 0; i < count; i++)
            {
                answer[i] = words[i];
            }

            return answer;
        }
        public double Task1(string text)
        {
            double answer = 0;
            // code here
            string[] words = GetWords(text);
            int punctuation = 0;
            int sentences = 0;

            for (int i = 0; i < text.Length; i++)
            {
                if (Regex.IsMatch("" + text[i], @"\p{P}")
                    && text[i] != '-' && text[i] != '\'')
                {
                    punctuation++;

                    bool dp = text[i] == '.'
                        && i > 0
                        && i + 1 < text.Length
                        && text[i - 1] >= '0' && text[i - 1] <= '9'
                        && text[i + 1] >= '0' && text[i + 1] <= '9';

                    if ((text[i] == '.' && !dp)
                        || text[i] == '!'
                        || text[i] == '?')
                    {
                        sentences++;
                    }
                }
            }

            if (sentences > 0)
            {
                answer = (double)(words.Length + punctuation) / sentences;
            }
            // end

            return answer;
        }

        public int Task2(string text, int vowels)
        {
            int answer = 0;

            // code here
            string[] words = GetWords(text);

            for (int i = 0; i < words.Length; i++)
            {
                int count = 0;

                for (int j = 0; j < words[i].Length; j++)
                {
                    if (IsVowel(words[i][j]))
                    {
                        count++;
                    }
                }
                if (count == 0)
                {
                    count = 1;
                }
                if (count == vowels)
                {
                    answer++;
                }
            }
            // end

            return answer;
        }

        public string Task3(string text, string[,] table)
        {
            string answer = "";
            // code here
            int i = 0;
            while (i < text.Length)
            {
                if (IsWord(text[i]))
                {
                    int start = i;

                    while (i < text.Length && IsWord(text[i]))
                    {
                        i++;
                    }
                    string word = "";
                    for (int j = start; j < i; j++)
                    {
                        word += text[j];
                    }
                    bool changed = false;

                    for (int j = 0; j < table.GetLength(0); j++)
                    {
                        if (word == table[j, 0])
                        {
                            answer += table[j, 1];
                            changed = true;
                            break;
                        }
                    }

                    if (!changed)
                    {
                        answer += word;
                    }
                }
                else
                {
                    answer += text[i];
                    i++;
                }
            }
            // end
            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;
            // code here
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] >= '0' && text[i] <= '9')
                {
                    answer += ConvertCharToInt(text[i]);
                }
            }
            // end
            return answer;
        }
        public int Task5(char[][] symbols, out char[][] letters)
        {
            int answer = 0;
            letters = new char[symbols.Length][];
            // code here
            for (int i = 0; i < symbols.Length; i++)
            {
                char[] unique = new char[symbols[i].Length];
                int count = 0;

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    if (IsLetter(symbols[i][j]))
                    {
                        int position = -1;

                        for (int k = 0; k < count; k++)
                        {
                            if (unique[k] == symbols[i][j])
                            {
                                position = k;
                                break;
                            }
                        }
                        if (position == -1)
                        {
                            unique[count] = symbols[i][j];
                            count++;
                        }
                    }
                }
                letters[i] = new char[count];
                for (int j = 0; j < count; j++)
                {
                    letters[i][j] = unique[j];
                }

                if (count > answer)
                {
                    answer = count;
                }
            }
            // end
            return answer;
        }
    }
}
