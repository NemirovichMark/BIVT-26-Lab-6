using System;
using System.Text;

namespace Lab6
{
    public class White
    {
        #region place for your methods (2+)

        private static readonly HashSet<char> VowelChars = new HashSet<char>
        {
            'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я',
            'А', 'Е', 'Ё', 'И', 'О', 'У', 'Ы', 'Э', 'Ю', 'Я',
            'a', 'e', 'i', 'o', 'u', 'y',
            'A', 'E', 'I', 'O', 'U', 'Y'
        };

        private bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'';
        }

        private bool IsSentenceEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }

        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            var words = new List<string>();
            int i = 0;

            while (i < text.Length)
            {
                if (char.IsLetterOrDigit(text[i]) || text[i] == '-' || text[i] == '\'')
                {
                    int start = i;
                    bool hasDigit = false;
                    bool hasLetter = false;

                    while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '-' || text[i] == '\''))
                    {
                        if (char.IsDigit(text[i]))
                            hasDigit = true;
                        if (char.IsLetter(text[i]))
                            hasLetter = true;
                        i++;
                    }

                    if (!hasDigit && hasLetter)
                    {
                        string word = text.Substring(start, i - start).Trim('-', '\'');
                        if (word.Length > 0)
                            words.Add(word);
                    }
                }
                else
                {
                    i++;
                }
            }

            return words.ToArray();
        }

        public string[] GetSentences(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            var sentences = new List<string>();
            int start = 0;

            for (int i = 0; i < text.Length; i++)
            {
                if (IsSentenceEnd(text[i]))
                {
                    string sentence = text.Substring(start, i - start).Trim();
                    if (sentence.Length > 0)
                        sentences.Add(sentence);
                    start = i + 1;
                }
            }

            if (start < text.Length)
            {
                string tail = text.Substring(start).Trim();
                if (tail.Length > 0)
                    sentences.Add(tail);
            }

            return sentences.ToArray();
        }

        public int ConvertCharToInt(char digit)
        {
            if (digit >= '0' && digit <= '9')
                return digit - '0';
            return 0;
        }

        private int CountSyllables(string word)
        {
            int count = 0;
            for (int i = 0; i < word.Length; i++)
            {
                if (VowelChars.Contains(word[i]))
                    count++;
            }
            return count == 0 ? 1 : count;
        }

        #endregion

        public double Task1(string text)
        {
            double answer = 0;

            // code here
            if (string.IsNullOrEmpty(text))
                return 0;

            string[] words = GetWords(text);
            string[] sentences = GetSentences(text);

            if (sentences.Length == 0)
                return 0;

            int punctuationCount = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (char.IsPunctuation(c))
                {
                    bool insideWord = (c == '-' || c == '\'') &&
                                      i > 0 && i + 1 < text.Length &&
                                      char.IsLetter(text[i - 1]) && char.IsLetter(text[i + 1]);
                    bool minusBeforeDigit = c == '-' &&
                                            i + 1 < text.Length &&
                                            char.IsDigit(text[i + 1]);
                    if (!insideWord && !minusBeforeDigit)
                        punctuationCount++;
                }
            }

            answer = (double)(words.Length + punctuationCount) / sentences.Length;
            // end

            return answer;
        }

        public int Task2(string text, int vowels)
        {
            int answer = 0;

            // code here
            if (string.IsNullOrEmpty(text) || vowels <= 0)
                return 0;

            string[] words = GetWords(text);

            for (int i = 0; i < words.Length; i++)
            {
                if (CountSyllables(words[i]) == vowels)
                    answer++;
            }
            // end

            return answer;
        }

        public string Task3(string text, string[,] table)
        {
            string answer = null;

            // code here
            if (text == null)
                return null;
            if (text.Length == 0 || table == null || table.GetLength(0) == 0)
                return text;

            var dict = new Dictionary<string, string>();
            int rows = table.GetLength(0);
            for (int i = 0; i < rows; i++)
            {
                string key = table[i, 0];
                string val = table[i, 1];
                if (!string.IsNullOrEmpty(key) && !dict.ContainsKey(key))
                    dict[key] = val;
            }

            var sb = new StringBuilder();
            int start = -1;

            for (int i = 0; i < text.Length; i++)
            {
                if (IsWordChar(text[i]))
                {
                    if (start == -1)
                        start = i;
                }
                else
                {
                    if (start != -1)
                    {
                        string token = text.Substring(start, i - start);
                        sb.Append(dict.TryGetValue(token, out string code) ? code : token);
                        start = -1;
                    }
                    sb.Append(text[i]);
                }
            }

            if (start != -1)
            {
                string token = text.Substring(start);
                sb.Append(dict.TryGetValue(token, out string code) ? code : token);
            }

            answer = sb.ToString();
            // end

            return answer;
        }

        public int Task4(string text)
        {
            int answer = 0;

            // code here
            if (string.IsNullOrEmpty(text))
                return 0;

            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsDigit(text[i]))
                    answer += ConvertCharToInt(text[i]);
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, out char[][] letters)
        {
            int answer = 0;
            letters = null;

            // code here
            if (symbols == null || symbols.Length == 0)
            {
                letters = Array.Empty<char[]>();
                return 0;
            }

            letters = new char[symbols.Length][];

            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null || symbols[i].Length == 0)
                {
                    letters[i] = Array.Empty<char>();
                    continue;
                }

                var uniqueSet = new HashSet<char>();
                var list = new List<char>();

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    char c = symbols[i][j];
                    if (char.IsLetter(c) && uniqueSet.Add(c))
                    {
                        list.Add(c);
                    }
                }

                letters[i] = list.ToArray();
                if (letters[i].Length > answer)
                    answer = letters[i].Length;
            }
            // end

            return answer;
        }
    }
}
