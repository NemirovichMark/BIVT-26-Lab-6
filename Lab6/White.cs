using System;

namespace Lab6
{
    public class White
    {
        #region  place for your methods (2+)


        #endregion
        //char[] punc = { '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/' };
        private string[] GetWords(string text)
        {
            string[] result = new string[text.Length];
            int count = 0;
            int start = -1;
            for (int i = 0; i <= text.Length; i++)
            {
                if (i < text.Length && IsTokenChar(text[i]))
                {
                    if (start == -1)
                        start = i;
                }
                else if (start != -1)
                {
                    string token = text.Substring(start, i - start);
                    if (IsWord(token))
                        result[count++] = token;
                    start = -1;
                }
            }
            Array.Resize(ref result, count);
            return result;
        }
        private string[] GetSentences(string text)
        {
            string[] result = new string[text.Length + 1];
            int count = 0;
            int start = 0;
            for (int i = 0; i <= text.Length; i++)
            {
                bool end = i == text.Length || text[i] == '.' || text[i] == '!' || text[i] == '?';
                if (!end)
                    continue;

                string s = text.Substring(start, Math.Min(i + 1, text.Length) - start).Trim();
                if (s.Any(char.IsLetterOrDigit))
                    result[count++] = s;
                start = i + 1;
            }
            Array.Resize(ref result, count);
            return result;
        }
        public int ConvertCharToInt(char digit)
        {
            return digit - '0';
        }
        private bool IsPunct(char c)
        {
            return char.IsPunctuation(c) && c != '-' && c != '\'' && c != '`';
        }
         

        private bool ContainsLetter(char[] arr, int count, char c)
        {
            for (int i = 0; i < count; i++)
                if (arr[i] == c)
                    return true;
            return false;
        }
        private bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'' || c == '`';
        }
        private bool IsWord(string token)
        {
            bool hasLetter = false;
            for (int i = 0; i < token.Length; i++)
            {
                if (char.IsLetter(token[i]))
                    hasLetter = true;
                else if (token[i] != '-' && token[i] != '\'' && token[i] != '`')
                    return false;
            }
            return hasLetter;
        }
        private bool IsTokenChar(char c)
        {
            return char.IsLetterOrDigit(c) || c == '-' || c == '\'' || c == '`';
        }
        private bool IsVowel(char c)
        {
            return "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY".IndexOf(c) >= 0;
        }



        public double Task1(string text)
        {
            double answer = 0;

            // code here
            if (string.IsNullOrWhiteSpace(text))
                return 0;
            int words=GetWords(text).Length;
            int punctuation = 0;
            for (int i = 0; i<text.Length;i++)
            {
                if (IsPunct(text[i]))
                    punctuation++;
            }
            int sentences=GetSentences(text).Length;
            if (sentences == 0)
                return 0;
            answer = (double)(words + punctuation) / sentences;
            
            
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
                int countVowels = 0;
                for (int j = 0; j < words[i].Length; j++)
                {
                    if (IsVowel(words[i][j]))
                        countVowels++;
                }
                if (countVowels == 0)
                    countVowels = 1;
                if (countVowels == vowels)
                    answer++;
            }


            // end

            return answer;
        }
        public string Task3(string text, string[,] table)
        {
            string answer = null;

            // code here
            int i = 0;
            while (i < text.Length)
            {
                if (char.IsLetterOrDigit(text[i]))
                {
                    int start = i;
                    while (i < text.Length && char.IsLetterOrDigit(text[i]))
                    {
                        i++;
                    }
                    string word = text.Substring(start, i - start);
                    string code = word;

                    for (int j = 0; j < table.GetLength(0); j++)
                    {
                        if (word == table[j, 0])
                        {
                            code = table[j, 1];
                            break;
                        }
                    }
                    answer += code;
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
            letters = null;

            // code here
            letters = new char[symbols.Length][];

            for (int i = 0; i < symbols.Length; i++)
            {
                letters[i] = new char[symbols[i].Length];
                int count = 0;

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    char current = symbols[i][j];
                    if (char.IsLetter(current) && !ContainsLetter(letters[i], count, current))
                    {
                        letters[i][count] = current;
                        count++;
                    }
                }

                Array.Resize(ref letters[i], count);
                if (count > answer)
                    answer = count;
            }

            // end

            return answer;
        }
    }
}
