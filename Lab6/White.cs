using System;
using System.Collections.Generic;
using System.Text;

namespace Lab6
{
    public class White
    {
        #region place for your methods (2+)

        private bool IsPunctuation(char c)
        {
            const string punctuation = ".!?,:\";–()[]{}/";
            return punctuation.IndexOf(c) >= 0;
        }

        private bool IsDelimiter(char c)
        {

            if (c == '-' || c == '\'')
                return false;

            return char.IsWhiteSpace(c) ||
                   char.IsSeparator(c) ||
                   IsPunctuation(c);
        }

        private bool IsWord(string token)
        {
            bool hasLetter = false;

            foreach (char c in token)
            {
                if (char.IsLetter(c))
                    hasLetter = true;
                else if (c != '-' && c != '\'')
                    return false;
            }

            return hasLetter;
        }

        private string[] GetWords(string text)
        {
            List<string> words = new List<string>();
            StringBuilder token = new StringBuilder();

            foreach (char c in text)
            {
                if (!IsDelimiter(c))
                {
                    token.Append(c);
                }
                else
                {
                    if (token.Length > 0)
                    {
                        string value = token.ToString();

                        if (IsWord(value))
                            words.Add(value);

                        token.Clear();
                    }
                }
            }

            if (token.Length > 0)
            {
                string value = token.ToString();

                if (IsWord(value))
                    words.Add(value);
            }

            return words.ToArray();
        }

        private int CountSentences(string text)
        {
            int count = 0;
            bool hasContent = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (c == '.' &&
                    i > 0 &&
                    i < text.Length - 1 &&
                    char.IsDigit(text[i - 1]) &&
                    char.IsDigit(text[i + 1]))
                {
                    hasContent = true;
                    continue;
                }

                if (c == '.' || c == '!' || c == '?')
                {
                    if (hasContent)
                        count++;

                    hasContent = false;

                    while (i + 1 < text.Length &&
                           (text[i + 1] == '.' ||
                            text[i + 1] == '!' ||
                            text[i + 1] == '?'))
                    {
                        i++;
                    }
                }
                else if (!char.IsWhiteSpace(c))
                {
                    hasContent = true;
                }
            }

            return count;
        }

        private int CountVowels(string word)
        {
            const string vowels = "аеёиоуыэюяaeiouy";
            int count = 0;

            foreach (char c in word)
            {
                if (vowels.IndexOf(char.ToLowerInvariant(c)) >= 0)
                    count++;
            }

            return count;
        }

        private string ReplaceWord(string word, string[,] table)
        {
            for (int i = 0; i < table.GetLength(0); i++)
            {
                if (table[i, 0] == word)
                    return table[i, 1] ?? "";
            }

            return word;
        }

        private int ConvertCharToInt(char digit)
        {
            return digit - '0';
        }

        private char[] GetDistinctLetters(char[] symbols)
        {
            List<char> result = new List<char>();

            foreach (char c in symbols)
            {
                if (char.IsLetter(c) && !result.Contains(c))
                    result.Add(c);
            }

            return result.ToArray();
        }

        #endregion

        public double Task1(string text)
        {
            string[] words = GetWords(text);
            int sentenceCount = CountSentences(text);

            if (sentenceCount == 0)
                return 0;

            int punctuationCount = 0;

            foreach (char c in text)
            {
                if (IsPunctuation(c))
                    punctuationCount++;
            }

            return (double)(words.Length + punctuationCount) / sentenceCount;
        }

        public int Task2(string text, int syllable)
        {
            if (syllable <= 0)
                return 0;

            int answer = 0;

            foreach (string word in GetWords(text))
            {
                int syllables = CountVowels(word);

                if (syllables == 0)
                    syllables = 1;

                if (syllables == syllable)
                    answer++;
            }

            return answer;
        }

        public string Task3(string text, string[,] table)
        {
            if (table == null || table.GetLength(1) < 2)
                return null;

            StringBuilder result = new StringBuilder();
            StringBuilder token = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (!IsDelimiter(c))
                {
                    token.Append(c);
                }
                else
                {
                    if (token.Length > 0)
                    {
                        string value = token.ToString();

                        result.Append(IsWord(value)
                            ? ReplaceWord(value, table)
                            : value);

                        token.Clear();
                    }

                    if (c == '.' &&
                        i > 0 &&
                        i < text.Length - 1 &&
                        char.IsDigit(text[i - 1]) &&
                        char.IsDigit(text[i + 1]))
                    {
                        result.Append(',');
                    }
                    else
                    {
                        result.Append(c);
                    }
                }
            }

            if (token.Length > 0)
            {
                string value = token.ToString();

                result.Append(IsWord(value)
                    ? ReplaceWord(value, table)
                    : value);
            }

            return result.ToString().TrimEnd();
        }

        public int Task4(string text)
        {
            int answer = 0;

            foreach (char c in text)
            {
                if (c >= '0' && c <= '9')
                    answer += ConvertCharToInt(c);
            }

            return answer;
        }

        public int Task5(char[][] symbols, out char[][] letters)
        {
            letters = new char[symbols.Length][];
            int answer = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                letters[i] = GetDistinctLetters(symbols[i]);

                if (letters[i].Length > answer)
                    answer = letters[i].Length;
            }

            return answer;
        }
    }
}
