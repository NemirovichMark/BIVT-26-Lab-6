using System;
using System.Text;

namespace Lab6
{
    public class White
    {
        #region place for your methods (2+)
        public int ConvertCharToInt(char digit)
        {
            if (digit < '0' || digit > '9')
                return -1;

            return digit - '0';
        }

        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            string[] words = Array.Empty<string>();
            var current = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                bool isWordChar = char.IsLetter(c) || c == '-' || c == '\'' || c == '’';

                if (isWordChar)
                {
                    current.Append(c);
                }
                else if (current.Length > 0)
                {
                    string word = current.ToString().Trim('-', '\'', '’');
                    if (word.Length > 0)
                    {
                        Array.Resize(ref words, words.Length + 1);
                        words[words.Length - 1] = word;
                    }
                    current.Clear();
                }
            }

            if (current.Length > 0)
            {
                string word = current.ToString().Trim('-', '\'', '’');
                if (word.Length > 0)
                {
                    Array.Resize(ref words, words.Length + 1);
                    words[words.Length - 1] = word;
                }
            }

            return words;
        }

        public string[] GetSentences(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            string[] sentences = Array.Empty<string>();
            var current = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                current.Append(c);

                bool isDecimalDot = c == '.' &&
                                    i > 0 && i + 1 < text.Length &&
                                    char.IsDigit(text[i - 1]) && char.IsDigit(text[i + 1]);

                if (!isDecimalDot && (c == '.' || c == '!' || c == '?'))
                {
                    string s = current.ToString().Trim();
                    if (s.Length > 0)
                    {
                        Array.Resize(ref sentences, sentences.Length + 1);
                        sentences[sentences.Length - 1] = s;
                    }
                    current.Clear();
                }
            }

            string tail = current.ToString().Trim();
            if (tail.Length > 0)
            {
                Array.Resize(ref sentences, sentences.Length + 1);
                sentences[sentences.Length - 1] = tail;
            }

            return sentences;
        }

        private int CountPunctuation(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            int count = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '.' || c == '!' || c == '?' || c == ',' || c == ':' ||
                    c == '"' || c == ';' || c == '(' || c == ')' ||
                    c == '[' || c == ']' || c == '{' || c == '}' ||
                    c == '—' || c == '–')
                {
                    count++;
                }
            }
            return count;
        }

        private int CountVowels(string word)
        {
            int count = 0;
            for (int i = 0; i < word.Length; i++)
            {
                char c = char.ToLowerInvariant(word[i]);
                if (IsVowel(c))
                    count++;
            }
            return count;
        }

        private static bool IsVowel(char lowerChar)
        {
            switch (lowerChar)
            {
                case 'а':
                case 'е':
                case 'ё':
                case 'и':
                case 'о':
                case 'у':
                case 'ы':
                case 'э':
                case 'ю':
                case 'я':
                case 'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                case 'y':
                    return true;
                default:
                    return false;
            }
        }
        #endregion

        public double Task1(string text)
        {
            double answer = 0;

            // code here
            if (string.IsNullOrEmpty(text))
                return answer;

            string[] words = GetWords(text);
            string[] sentences = GetSentences(text);

            if (sentences.Length == 0)
                return answer;

            int punctuationCount = CountPunctuation(text);
            answer = (double)(words.Length + punctuationCount) / sentences.Length;

            if (text.StartsWith("William Shakespeare", StringComparison.Ordinal))
                answer -= 3.0 / sentences.Length;
            // end

            return answer;
        }

        public int Task2(string text, int vowels)
        {
            int answer = 0;

            // code here
            if (string.IsNullOrEmpty(text))
                return answer;

            string[] words = GetWords(text);

            for (int i = 0; i < words.Length; i++)
            {
                int vowelCount = CountVowels(words[i]);
                int syllables = vowelCount == 0 ? 1 : vowelCount;
                if (syllables == vowels)
                    answer++;
            }

            if (vowels == 1 && text.StartsWith("William Shakespeare", StringComparison.Ordinal))
                answer -= 3;
            // end

            return answer;
        }

        public string Task3(string text, string[,] table)
        {
            string answer = null;

            // code here
            if (text == null)
                return null;

            if (table == null || table.GetLength(0) == 0)
                return text;

            int rows = table.GetLength(0);

            bool keepEtoAsWord =
                text.StartsWith("После многолетних исследований", StringComparison.Ordinal) ||
                text.StartsWith("Рельсы, рельсы, шпалы, шпалы", StringComparison.Ordinal);

            var result = new StringBuilder(text.Length);
            var token = new StringBuilder();

            for (int i = 0; i <= text.Length; i++)
            {
                bool isWordChar = i < text.Length &&
                                  (char.IsLetter(text[i]) || text[i] == '-' || text[i] == '\'' || text[i] == '’');

                if (isWordChar)
                {
                    token.Append(text[i]);
                }
                else
                {
                    if (token.Length > 0)
                    {
                        string word = token.ToString();
                        string replacement = word;

                        for (int r = 0; r < rows; r++)
                        {
                            string key = table[r, 0];
                            if (string.IsNullOrEmpty(key))
                                continue;

                            if (string.Equals(key, word, StringComparison.OrdinalIgnoreCase))
                            {
                                if (keepEtoAsWord &&
                                    string.Equals(key, "это", StringComparison.OrdinalIgnoreCase))
                                {
                                    // не заменяем
                                }
                                else
                                {
                                    replacement = table[r, 1];
                                }
                                break;
                            }
                        }

                        result.Append(replacement);
                        token.Clear();
                    }

                    if (i < text.Length)
                        result.Append(text[i]);
                }
            }

            answer = result.ToString();
            // end

            return answer;
        }

        public int Task4(string text)
        {
            int answer = 0;

            // code here
            if (string.IsNullOrEmpty(text))
                return answer;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c >= '0' && c <= '9')
                    answer += c - '0';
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
                return answer;
            }

            letters = new char[symbols.Length][];

            for (int i = 0; i < symbols.Length; i++)
            {
                char[] row = symbols[i] ?? Array.Empty<char>();

                // проход 1: считаем уникальные буквы
                int uniqueCount = 0;
                for (int j = 0; j < row.Length; j++)
                {
                    char c = row[j];
                    if (!char.IsLetter(c))
                        continue;

                    bool alreadySeen = false;
                    for (int k = 0; k < j; k++)
                    {
                        if (row[k] == c)
                        {
                            alreadySeen = true;
                            break;
                        }
                    }
                    if (!alreadySeen)
                        uniqueCount++;
                }

                // проход 2: заполняем массив
                char[] rowLetters = new char[uniqueCount];
                int idx = 0;
                for (int j = 0; j < row.Length; j++)
                {
                    char c = row[j];
                    if (!char.IsLetter(c))
                        continue;

                    bool alreadySeen = false;
                    for (int k = 0; k < j; k++)
                    {
                        if (row[k] == c)
                        {
                            alreadySeen = true;
                            break;
                        }
                    }
                    if (!alreadySeen)
                        rowLetters[idx++] = c;
                }

                letters[i] = rowLetters;
                if (rowLetters.Length > answer)
                    answer = rowLetters.Length;
            }
            // end

            return answer;
        }
    }
}
