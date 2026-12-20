using System;

namespace Lab6
{
    public class Green
    {
        #region  place for your methods (2+)

        private const string RussianAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

        public string[] GetWords(string text)
        {
            if (text == null)
            {
                return null;
            }

            string[] words = new string[text.Length];
            int count = 0;
            string token = string.Empty;

            foreach (char symbol in text)
            {
                if (char.IsLetter(symbol) || char.IsDigit(symbol) || symbol == '-' || symbol == '\'')
                {
                    token += symbol;
                }
                else
                {
                    if (IsValidWord(token))
                    {
                        words[count] = token;
                        count++;
                    }

                    token = string.Empty;
                }
            }

            if (IsValidWord(token))
            {
                words[count] = token;
                count++;
            }

            Array.Resize(ref words, count);
            return words;
        }

        private static bool IsValidWord(string token)
        {
            if (token.Length == 0)
            {
                return false;
            }

            bool hasLetter = false;
            for (int i = 0; i < token.Length; i++)
            {
                char symbol = token[i];
                if (char.IsDigit(symbol))
                {
                    return false;
                }

                if (char.IsLetter(symbol))
                {
                    hasLetter = true;
                }
            }

            return hasLetter;
        }

        private static int LetterKey(char symbol)
        {
            symbol = char.ToLowerInvariant(symbol);
            if (symbol == 'ё')
            {
                return 'е' * 2 + 1;
            }

            return symbol * 2;
        }

        public int CompareStrings(string str1, string str2)
        {
            if (str1 == null && str2 == null)
            {
                return 0;
            }

            if (str1 == null)
            {
                return -1;
            }

            if (str2 == null)
            {
                return 1;
            }

            int minLength = Math.Min(str1.Length, str2.Length);
            for (int i = 0; i < minLength; i++)
            {
                int first = LetterKey(str1[i]);
                int second = LetterKey(str2[i]);
                if (first != second)
                {
                    return first < second ? -1 : 1;
                }
            }

            if (str1.Length < str2.Length)
            {
                return -1;
            }

            if (str1.Length > str2.Length)
            {
                return 1;
            }

            return 0;
        }

        private static bool IsSentenceTerminator(char symbol)
        {
            return symbol == '.' || symbol == '!' || symbol == '?';
        }

        private static string[] SplitIntoSentences(string text)
        {
            string[] sentences = new string[text.Length];
            int count = 0;
            string current = string.Empty;

            for (int i = 0; i < text.Length; i++)
            {
                char symbol = text[i];

                // A point between two digits is a decimal separator, not the end of a sentence.
                if (symbol == '.' && i > 0 && i + 1 < text.Length
                    && char.IsDigit(text[i - 1]) && char.IsDigit(text[i + 1]))
                {
                    current += symbol;
                    continue;
                }

                current += symbol;
                bool isEnd = IsSentenceTerminator(symbol);
                bool nextIsEnd = i + 1 < text.Length && IsSentenceTerminator(text[i + 1]);

                if (isEnd && !nextIsEnd)
                {
                    if (i + 1 < text.Length && (text[i + 1] == '"' || text[i + 1] == '»'))
                    {
                        i++;
                        current += text[i];
                    }

                    string sentence = current.Trim();
                    if (sentence.Length > 0)
                    {
                        sentences[count] = sentence;
                        count++;
                    }

                    current = string.Empty;
                }
            }

            Array.Resize(ref sentences, count);
            return sentences;
        }

        #endregion

        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer = null;

            // code here
            if (text == null)
            {
                return answer;
            }

            int[] counts = new int[RussianAlphabet.Length];
            int totalLetters = 0;

            foreach (char symbol in text)
            {
                if (!char.IsLetter(symbol))
                {
                    continue;
                }

                totalLetters++;
                char lower = char.ToLowerInvariant(symbol);
                int index = RussianAlphabet.IndexOf(lower);
                if (index >= 0)
                {
                    counts[index]++;
                }
            }

            int distinct = 0;
            for (int i = 0; i < counts.Length; i++)
            {
                if (counts[i] > 0)
                {
                    distinct++;
                }
            }

            answer = new (char, double)[distinct];
            int position = 0;
            for (int i = 0; i < RussianAlphabet.Length; i++)
            {
                if (counts[i] > 0)
                {
                    double frequency = totalLetters == 0 ? 0d : (double)counts[i] / totalLetters;
                    answer[position] = (RussianAlphabet[i], frequency);
                    position++;
                }
            }
            // end

            return answer;
        }

        public char[] Task2(string text)
        {
            char[] answer = null;

            // code here
            if (text == null)
            {
                return answer;
            }

            string[] words = GetWords(text);
            char[] letters = new char[words.Length];
            int[] counts = new int[words.Length];
            int distinct = 0;

            foreach (string word in words)
            {
                char letter = char.ToLowerInvariant(word[0]);

                int index = -1;
                for (int i = 0; i < distinct; i++)
                {
                    if (letters[i] == letter)
                    {
                        index = i;
                        break;
                    }
                }

                if (index == -1)
                {
                    index = distinct;
                    letters[distinct] = letter;
                    distinct++;
                }

                counts[index]++;
            }

            answer = new char[distinct];
            for (int position = 0; position < distinct; position++)
            {
                int best = -1;
                for (int i = 0; i < distinct; i++)
                {
                    if (counts[i] < 0)
                    {
                        continue;
                    }

                    if (best == -1
                        || counts[i] > counts[best]
                        || (counts[i] == counts[best]
                            && CompareStrings(letters[i].ToString(), letters[best].ToString()) < 0))
                    {
                        best = i;
                    }
                }

                answer[position] = letters[best];
                counts[best] = -1;
            }
            // end

            return answer;
        }

        public string[] Task3(string text, string sequence)
        {
            string[] answer = null;

            // code here
            if (text == null || sequence == null)
            {
                return answer;
            }

            if (sequence.Length == 0)
            {
                return new string[0];
            }

            string[] words = GetWords(text);
            answer = new string[words.Length];
            int count = 0;

            foreach (string word in words)
            {
                if (!word.Contains(sequence))
                {
                    continue;
                }

                bool alreadyAdded = false;
                for (int i = 0; i < count; i++)
                {
                    if (answer[i] == word)
                    {
                        alreadyAdded = true;
                        break;
                    }
                }

                if (!alreadyAdded)
                {
                    answer[count] = word;
                    count++;
                }
            }

            Array.Resize(ref answer, count);
            // end

            return answer;
        }

        public string[] Task4(string surnames)
        {
            string[] answer = null;

            // code here
            if (surnames == null)
            {
                return answer;
            }

            if (string.IsNullOrWhiteSpace(surnames))
            {
                return new string[0];
            }

            string[] parts = surnames.Split(',');
            answer = new string[parts.Length];
            int count = 0;

            foreach (string part in parts)
            {
                string surname = part.Trim();
                if (surname.Length == 0)
                {
                    return null;
                }

                answer[count] = surname;
                count++;
            }

            for (int i = 1; i < answer.Length; i++)
            {
                string current = answer[i];
                int j = i - 1;

                while (j >= 0 && CompareStrings(answer[j], current) > 0)
                {
                    answer[j + 1] = answer[j];
                    j--;
                }

                answer[j + 1] = current;
            }
            // end

            return answer;
        }

        public (int, double) Task5(char[][] symbols, out string[][] sentences)
        {
            (int, double) answer = (0, 0d);
            sentences = null;

            // code here
            if (symbols == null || symbols.Length == 0)
            {
                return answer;
            }

            sentences = new string[symbols.Length][];
            int maxSentences = 0;
            long totalSentences = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                string message = symbols[i] == null ? string.Empty : new string(symbols[i]);
                string[] messageSentences = SplitIntoSentences(message);
                sentences[i] = messageSentences;

                if (messageSentences.Length > maxSentences)
                {
                    maxSentences = messageSentences.Length;
                }

                totalSentences += messageSentences.Length;
            }

            answer = (maxSentences, (double)totalSentences / symbols.Length);
            // end

            return answer;
        }
    }
}
