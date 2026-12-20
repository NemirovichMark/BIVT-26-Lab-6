using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)
        private string Reverse(string text, int start, int end)
        {
            char[] chars = text.ToCharArray();

            while (start < end)
            {
                char temp = chars[start];
                chars[start] = chars[end];
                chars[end] = temp;

                start++;
                end--;
            }

            return new string(chars);
        }

        private bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'';
        }
        // 2
        private string AddSpaces(string input, int lineSize)
        {
            if (string.IsNullOrEmpty(input) || input.Length >= lineSize)
                return input;

            string[] words = input.Split(' ');
            if (words.Length <= 1)
                return input;

            int gaps = words.Length - 1;
            int extraSpaces = lineSize - input.Length;
            int baseSpaces = extraSpaces / gaps;
            int remainder = extraSpaces % gaps;

            string result = words[0];
            for (int i = 1; i < words.Length; i++)
            {
                int spacesCount = 1 + baseSpaces + (i <= remainder ? 1 : 0);
                result += new string(' ', spacesCount) + words[i];
            }

            return result;
        }

        // 3

        private char[] GetUnmatchedCodes(string text, int n)
        {
            if (n <= 0)
                return Array.Empty<char>();

            char[] codes = new char[n];
            int count = 0;

            for (int code = 32; code <= 126 && count < n; code++)
            {
                char ch = (char)code;
                if (text == null || !text.Contains(ch))
                {
                    codes[count++] = ch;
                }
            }

            if (count < n)
            {
                Array.Resize(ref codes, count);
            }

            return codes;
        }

        // 4

        private string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            string[] words = new string[text.Length / 2 + 1];
            int count = 0;
            int start = -1;

            for (int i = 0; i <= text.Length; i++)
            {
                if (i < text.Length && (IsWordChar(text[i]) || char.IsDigit(text[i])))
                {
                    if (start == -1)
                        start = i;
                }
                else
                {
                    if (start != -1)
                    {
                        string token = text.Substring(start, i - start);
                        bool isPureWord = true;
                        bool hasLetter = false;

                        for (int j = 0; j < token.Length; j++)
                        {
                            if (char.IsDigit(token[j]))
                            {
                                isPureWord = false;
                                break;
                            }
                            if (char.IsLetter(token[j]))
                            {
                                hasLetter = true;
                            }
                        }

                        if (isPureWord && hasLetter)
                        {
                            words[count++] = token;
                        }

                        start = -1;
                    }
                }
            }

            Array.Resize(ref words, count);
            return words;
        }

        private int CountSyllables(string word)
        {
            string vowels = "аеёиоуыэюяaeiouy";
            int syllables = 0;

            for (int i = 0; i < word.Length; i++)
            {
                char lower = char.ToLower(word[i]);
                if (vowels.Contains(lower))
                {
                    syllables++;
                }
            }

            return syllables == 0 ? 1 : syllables;
        }

        // 5

        private string FormatSentences(string rawText)
        {
            if (string.IsNullOrEmpty(rawText))
                return string.Empty;

            string[] sentences = new string[rawText.Length / 2 + 1];
            int count = 0;
            int start = 0;

            for (int i = 0; i < rawText.Length; i++)
            {
                char c = rawText[i];
                if (c == '.' || c == '!' || c == '?')
                {
                    // Проверяем, не является ли точка десятичным разделителем внутри числа (например, 1.6)
                    bool isDecimalPoint = c == '.' &&
                                          i > 0 && i + 1 < rawText.Length &&
                                          char.IsDigit(rawText[i - 1]) && char.IsDigit(rawText[i + 1]);

                    if (!isDecimalPoint)
                    {
                        string sentence = rawText.Substring(start, i - start + 1).Trim();
                        if (sentence.Length > 0)
                        {
                            sentences[count++] = sentence;
                        }
                        start = i + 1;
                    }
                }
            }

            if (start < rawText.Length)
            {
                string tail = rawText.Substring(start).Trim();
                if (tail.Length > 0)
                {
                    sentences[count++] = tail;
                }
            }

            Array.Resize(ref sentences, count);
            return string.Join(Environment.NewLine, sentences);
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            if (string.IsNullOrEmpty(text))
                return text;

            int start = -1;

            for (int i = 0; i <= text.Length; i++)
            {
                if (i < text.Length && (IsWordChar(text[i]) || char.IsDigit(text[i])))
                {
                    if (start == -1)
                    {
                        start = i;
                    }
                }
                else
                {
                    if (start != -1)
                    {
                        bool isPureWord = true;
                        bool hasLetter = false;

                        for (int j = start; j < i; j++)
                        {
                            if (char.IsDigit(text[j]))
                            {
                                isPureWord = false;
                                break;
                            }
                            if (char.IsLetter(text[j]))
                            {
                                hasLetter = true;
                            }
                        }
                        if (isPureWord && hasLetter)
                        {
                            text = Reverse(text, start, i - 1);
                        }

                        start = -1;
                    }
                }
            }

            // end

            return text;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            if (string.IsNullOrEmpty(text) || lineSize <= 0)
                return Array.Empty<string>();

            string[] tokens = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] lines = new string[tokens.Length];
            int lineCount = 0;
            string currentLine = "";

            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i];

                if (currentLine.Length == 0)
                {
                    currentLine = token;
                }
                else if (currentLine.Length + 1 + token.Length <= lineSize)
                {
                    currentLine += " " + token;
                }
                else
                {
                    lines[lineCount++] = AddSpaces(currentLine, lineSize);
                    currentLine = token;
                }
            }
            if (currentLine.Length > 0)
            {
                lines[lineCount++] = currentLine;
            }

            Array.Resize(ref lines, lineCount);
            return lines;
            // end

            //return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (string.IsNullOrEmpty(text) || n <= 0)
            {
                table = Array.Empty<(string, char)>();
                return text;
            }

            char[] codes = GetUnmatchedCodes(text, n);

            var pairs = Enumerable.Range(0, text.Length - 1)
                .Where(i => char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                .Select(i => new { Pair = text.Substring(i, 2), Index = i })
                .GroupBy(x => x.Pair)
                .Select(g => new
                {
                    Pair = g.Key,
                    Count = g.Count(),
                    FirstIndex = g.Min(x => x.Index)
                })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.FirstIndex)
                .Take(codes.Length)
                .ToArray();

            table = new (string, char)[pairs.Length];
            answer = text;

            for (int i = 0; i < pairs.Length; i++)
            {
                string pair = pairs[i].Pair;
                char code = codes[i];

                table[i] = (pair, code);
                answer = answer.Replace(pair, code.ToString());
            }
            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string[] words = GetWords(text);
            if (words.Length == 0)
                return new int[0, 2];

            int[] syllableCounts = new int[words.Length];
            int maxSyllables = 0;

            for (int i = 0; i < words.Length; i++)
            {
                int s = CountSyllables(words[i]);
                syllableCounts[i] = s;
                if (s > maxSyllables)
                    maxSyllables = s;
            }

            answer = new int[maxSyllables, 2];
            for (int i = 0; i < maxSyllables; i++)
            {
                answer[i, 0] = i + 1;
            }

            for (int i = 0; i < syllableCounts.Length; i++)
            {
                answer[syllableCounts[i] - 1, 1]++;
            }

            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            if (symbols == null)
            {
                texts = Array.Empty<string>();
                return 0;
            }

            texts = new string[symbols.Length];

            if (words == null)
            {
                words = new string[symbols.Length][];
            }

            for (int i = 0; i < symbols.Length; i++)
            {
                string rawText = symbols[i] == null ? string.Empty : new string(symbols[i]);
                texts[i] = FormatSentences(rawText);

                string[] existingWords = words[i] ?? Array.Empty<string>();
                string[] articleWords = GetWords(rawText);

                string[] combined = new string[existingWords.Length + articleWords.Length];
                int count = 0;

                for (int j = 0; j < existingWords.Length; j++)
                {
                    if (existingWords[j] != null)
                    {
                        combined[count++] = existingWords[j];
                    }
                }
                for (int j = 0; j < articleWords.Length; j++)
                {
                    string lowerWord = articleWords[j].ToLower();
                    if (Array.IndexOf(combined, lowerWord, 0, count) == -1)
                    {
                        combined[count++] = lowerWord;
                        answer++;
                    }
                }

                Array.Resize(ref combined, count);
                words[i] = combined;
            }
            // end

            return answer;
        }
    }
}
