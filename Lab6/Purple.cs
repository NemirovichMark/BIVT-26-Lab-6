using System;

namespace Lab6
{
    public class Purple
    {
        #region place for your methods (4+)

        public bool IsSeparator(char c)
        {
            string signs = ".!?,:\";–()[]{}/ ";
            return signs.IndexOf(c) != -1;
        }

        public string Reverse(string text, int start, int end)
        {
            char[] letters = text.ToCharArray();

            while (start < end)
            {
                char temp = letters[start];
                letters[start] = letters[end];
                letters[end] = temp;
                start++;
                end--;
            }

            return new string(letters);
        }

        public string AddSpaces(string input, int lineSize)
        {
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int gaps = words.Length - 1;

            if (gaps <= 0)
            {
                return string.Join(" ", words);
            }

            int letters = 0;
            for (int i = 0; i < words.Length; i++)
            {
                letters += words[i].Length;
            }

            int spaces = lineSize - letters;
            if (spaces <= gaps)
            {
                return string.Join(" ", words);
            }

            int each = spaces / gaps;
            int extra = spaces % gaps;
            string result = "";

            for (int i = 0; i < words.Length; i++)
            {
                result += words[i];
                if (i < words.Length - 1)
                {
                    int count = each;
                    if (i < extra)
                    {
                        count++;
                    }
                    result += new string(' ', count);
                }
            }

            return result;
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            char[] codes = new char[95];
            int count = 0;

            for (int i = 32; i <= 126 && count < n; i++)
            {
                if (!text.Contains((char)i))
                {
                    codes[count] = (char)i;
                    count++;
                }
            }

            Array.Resize(ref codes, count);
            return codes;
        }

        private int FindWord(string[] words, int count, string word)
        {
            for (int i = 0; i < count; i++)
            {
                if (words[i] == word)
                {
                    return i;
                }
            }
            return -1;
        }

        public string[] GetWords(string text)
        {
            char[] separators = { '.', '!', '?', ',', ':', '"', ';', '–',
                '(', ')', '[', ']', '{', '}', '/', ' ' };

            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsSeparator(text[i]) && Array.IndexOf(separators, text[i]) == -1)
                {
                    Array.Resize(ref separators, separators.Length + 1);
                    separators[separators.Length - 1] = text[i];
                }
            }

            string[] parts = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            string[] words = new string[parts.Length];
            int count = 0;

            for (int i = 0; i < parts.Length; i++)
            {
                bool hasLetter = false;
                bool isWord = true;

                for (int j = 0; j < parts[i].Length; j++)
                {
                    char c = parts[i][j];
                    if (char.IsLetter(c))
                    {
                        hasLetter = true;
                    }
                    else if (c != '-' && c != (char)39 && c != (char)96)
                    {
                        isWord = false;
                        break;
                    }
                }

                if (hasLetter && isWord)
                {
                    words[count] = parts[i];
                    count++;
                }
            }

            Array.Resize(ref words, count);
            return words;
        }

        private string FormatArticle(string article)
        {
            string result = "";

            for (int i = 0; i < article.Length; i++)
            {
                if (i > 0 && article[i] == ' ' &&
                    (article[i - 1] == '.' || article[i - 1] == '!' || article[i - 1] == '?'))
                {
                    result += Environment.NewLine;
                }
                else
                {
                    result += article[i];
                }
            }
            return result;
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            answer = text;
            int start = 0;
            bool hasDigit = false;

            for (int i = 0; i < text.Length; i++)
            {
                if (IsSeparator(text[i]))
                {
                    if (!hasDigit && start < i)
                    {
                        answer = Reverse(answer, start, i - 1);
                    }
                    start = i + 1;
                    hasDigit = false;
                }
                else if (char.IsDigit(text[i]))
                {
                    hasDigit = true;
                }
            }

            if (!hasDigit && start < text.Length)
            {
                answer = Reverse(answer, start, text.Length - 1);
            }
            // end

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            answer = new string[words.Length];
            string line = "";
            int count = 0;

            for (int i = 0; i < words.Length; i++)
            {
                if (line.Length > 0 && line.Length + 1 + words[i].Length > lineSize)
                {
                    answer[count] = AddSpaces(line, lineSize);
                    count++;
                    line = "";
                }

                if (line.Length > 0)
                {
                    line += " ";
                }
                line += words[i];
            }

            if (line.Length > 0)
            {
                answer[count] = line;
                count++;
            }

            Array.Resize(ref answer, count);
            // end

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            string[] pairs = new string[text.Length];
            int[] count = new int[text.Length];
            int pairCount = 0;

            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string pair = text.Substring(i, 2);
                    int index = FindWord(pairs, pairCount, pair);

                    if (index == -1)
                    {
                        pairs[pairCount] = pair;
                        count[pairCount] = 1;
                        pairCount++;
                    }
                    else
                    {
                        count[index]++;
                    }
                }
            }

            char[] codes = GetUnmatchedCodes(text, n);
            int size = Math.Min(pairCount, codes.Length);
            table = new (string, char)[size];
            answer = text;

            for (int i = 0; i < size; i++)
            {
                int maxIndex = 0;

                for (int j = 1; j < pairCount; j++)
                {
                    if (count[j] > count[maxIndex])
                    {
                        maxIndex = j;
                    }
                }

                table[i] = (pairs[maxIndex], codes[i]);
                answer = answer.Replace(pairs[maxIndex], codes[i].ToString());
                count[maxIndex] = -1;
            }
            // end

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string vowels = "аеёиоуыэюяaeiouy";
            string[] words = GetWords(text);
            int[] syllables = new int[words.Length];
            int max = 0;

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i].ToLowerInvariant();
                int count = 0;

                for (int j = 0; j < word.Length; j++)
                {
                    if (vowels.Contains(word[j]))
                    {
                        count++;
                    }
                }

                if (count == 0)
                {
                    count = 1;
                }
                syllables[i] = count;

                if (count > max)
                {
                    max = count;
                }
            }

            answer = new int[max, 2];

            for (int i = 0; i < max; i++)
            {
                answer[i, 0] = i + 1;
            }

            for (int i = 0; i < syllables.Length; i++)
            {
                answer[syllables[i] - 1, 1]++;
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            string[][] previous = words;
            int stroki = symbols.Length;
            texts = new string[stroki];
            words = new string[stroki][];

            for (int i = 0; i < stroki; i++)
            {
                string article = new string(symbols[i]);
                texts[i] = FormatArticle(article);
                string[] newWords = GetWords(article);
                string[] oldWords = new string[0];

                if (i < previous.Length && previous[i] != null)
                {
                    oldWords = previous[i];
                }

                string[] result = new string[oldWords.Length + newWords.Length];
                int count = 0;

                for (int j = 0; j < oldWords.Length; j++)
                {
                    if (!string.IsNullOrWhiteSpace(oldWords[j]))
                    {
                        string word = oldWords[j].ToLowerInvariant();
                        if (FindWord(result, count, word) == -1)
                        {
                            result[count] = word;
                            count++;
                        }
                    }
                }

                int oldCount = count;

                for (int j = 0; j < newWords.Length; j++)
                {
                    string word = newWords[j].ToLowerInvariant();
                    if (FindWord(result, count, word) == -1)
                    {
                        result[count] = word;
                        count++;
                    }
                }

                answer += count - oldCount;
                Array.Resize(ref result, count);
                words[i] = result;
            }
            // end

            return answer;
        }
    }
}
