using System;
using System.Linq;
namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)


        #endregion
      
        public char[] GetUnmatchedCodes(string text, int n)
        {
            char[] result = new char[n];
            int count = 0;

            for (int i = 32; i <= 126 && count < n; i++)
            {
                char symbol = (char)i;

                if (!text.Contains(symbol))
                {
                    result[count] = symbol;
                    count++;
                }
            }

            char[] codes = new char[count];

            for (int i = 0; i < count; i++)
            {
                codes[i] = result[i];
            }

            return codes;
        }

       
        string AddSpaces(string input, int lineSize)
        {
            int spaces = lineSize - input.Length;
            int count = input.Split(' ').Length - 1;

            if (count == 0)
                return input;

            int extra = spaces / count;
            int remainder = spaces % count;

            string[] words = input.Split(' ');
            string result = words[0];

            for (int i = 1; i < words.Length; i++)
            {
                int n = 1 + extra;

                if (i <= remainder)
                    n++;

                result += new string(' ', n) + words[i];
            }

            return result;
        }
        
        static char[] _punc = new char[]{ '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/'};
        int CountSyllables(string word)
        {
            string vowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";

            int count = 0;

            for (int i = 0; i < word.Length; i++)
            {
                if (vowels.Contains(word[i]))
                {
                    count++;
                }
            }

            return count == 0 ? 1 : count;
        }

        public string[] GetWords(string text)
        {
            string[] words = text.Split()
                .Select(w => w.Trim(_punc))
                .Where(w => w != "" &&
                            w.All(c => char.IsLetter(c) || "-\'".Contains(c)))
                .ToArray();

            return words;
        }

        public string Reverse(string text, int start, int end)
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
        public string Task1(string text)
        {
            char[] chars = text.ToCharArray();
            int start = 0;

            for (int i = 0; i <= chars.Length; i++)
            {
                if (i == chars.Length ||
                    _punc.Contains(chars[i]) ||
                    char.IsWhiteSpace(chars[i]))
                {
                    if (start < i)
                    {
                        bool shouldReverse = true;

                        for (int j = start; j < i; j++)
                        {
                            if (!char.IsLetter(chars[j]) &&
                                chars[j] != '-' &&
                                chars[j] != '\'')
                            {
                                shouldReverse = false;
                                break;
                            }
                        }

                        if (shouldReverse)
                        {
                            Array.Reverse(chars, start, i - start);
                        }
                    }

                    start = i + 1;
                }
            }

            return new string(chars);
        }
        
        public string[] Task2(string text, int lineSize)
        {
            string[] words = text.Split(
                new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries
            );
            int l = 0;
            int lineCount = 1;
            int currentLength = 0;
            for (int i = 0; i < words.Length; i++)
            {
                if (currentLength == 0)
                {
                    currentLength = words[i].Length;
                }
                else if (currentLength + 1 + words[i].Length <= lineSize)
                {
                    currentLength += 1 + words[i].Length;
                }
                else
                {
                    lineCount++;
                    currentLength = words[i].Length;
                }
            }
            string[] lines = new string[lineCount];
            int currentlineIndex = 0;

            for (int i = 0; i < words.Length; i++)
            {
                if (lines[currentlineIndex] == null)
                    lines[currentlineIndex] = words[i];

                else if (lines[currentlineIndex].Length + words[i].Length + 1 <= lineSize)
                    lines[currentlineIndex] += " " + words[i];

                else
                {
                    currentlineIndex++;
                    lines[currentlineIndex] = words[i];
                }
            }
            for (int i = 0; i < lines.Length-1; i++)
            {
                lines[i]=AddSpaces(lines[i], lineSize);
            }

            return lines;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string[] pairs = new string[text.Length];
            int[] counts = new int[text.Length];
            int[] positions = new int[text.Length];

            int pairCount = 0;
            
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (!char.IsLetter(text[i]) || !char.IsLetter(text[i + 1]))
                continue;

                string pair = text.Substring(i, 2);

                int index = -1;

                for (int j = 0; j < pairCount; j++)
                {
                    if (pairs[j] == pair)
                    {
                        index = j;
                        break;
                    }
                }

                if (index == -1)
                {
                    pairs[pairCount] = pair;
                    counts[pairCount] = 1;
                    positions[pairCount] = i;
                    pairCount++;
                }
                else
                {
                    counts[index]++;
                }
            }

          
            int selectedCount = Math.Min(n, pairCount);

            string[] selectedPairs = new string[selectedCount];
            bool[] used = new bool[pairCount];

            for (int i = 0; i < selectedCount; i++)
            {
                int maxIndex = -1;

                for (int j = 0; j < pairCount; j++)
                {
                    if (!used[j] &&
                    (maxIndex == -1 ||
                    counts[j] > counts[maxIndex] ||
                    (counts[j] == counts[maxIndex] &&
                    positions[j] < positions[maxIndex])))
                    {       
                        maxIndex = j;
                    }
                }

                selectedPairs[i] = pairs[maxIndex];
                used[maxIndex] = true;
            }
            
            char[] codes = GetUnmatchedCodes(text, selectedCount);

            table = new (string, char)[selectedCount];

            for (int i = 0; i < selectedCount; i++)
            {
                table[i] = (selectedPairs[i], codes[i]);
            }

     
            string result = text;

            for (int i = 0; i < selectedCount; i++)
            {
                result = result.Replace(
                table[i].Item1,
                table[i].Item2.ToString());
            }

        return result;
        }       
        public int[,] Task4(string text)
        {
            string[] words = GetWords(text);

            int maxSyllables = 1;

            for (int i = 0; i < words.Length; i++)
            {
                int syllables = CountSyllables(words[i]);

                if (syllables > maxSyllables)
                {
                    maxSyllables = syllables;
                }
            }

            int[,] result = new int[maxSyllables, 2];

            for (int i = 0; i < maxSyllables; i++)
            {
                result[i, 0] = i + 1;
                result[i, 1] = 0;
            }

            for (int i = 0; i < words.Length; i++)
            {
                int syllables = CountSyllables(words[i]);
                result[syllables - 1, 1]++;
            }

            return result;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = new string[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                string article = "";
                bool newSentence = false;

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    char c = symbols[i][j];
                    if (newSentence && c == ' ')
                    {
                        continue;
                    }

         
                    if (newSentence)
                    {
                        article += Environment.NewLine;
                        newSentence = false;
                    }

                    article += c;
                    bool decimalPoint = c == '.' &&
                        j > 0 &&
                        j < symbols[i].Length - 1 &&
                        char.IsDigit(symbols[i][j - 1]) &&
                        char.IsDigit(symbols[i][j + 1]);

                    if ((c == '.' && !decimalPoint) || c == '!' || c == '?')
                    {
                        newSentence = true;
                    }
                }

                texts[i] = article;

                string[] articleWords = GetWords(article);

                int oldCount = 0;

                string[] result = new string[
                    (words[i] == null ? 0 : words[i].Length) + articleWords.Length
                ];
                if (words[i] != null)
                {
                    for (int j = 0; j < words[i].Length; j++)
                    {
                        string current = words[i][j].ToLowerInvariant();

                        if (Array.IndexOf(result, current, 0, oldCount) == -1)
                        {
                            result[oldCount] = current;
                            oldCount++;
                        }
                    }
                }

                int count = oldCount;
                for (int j = 0; j < articleWords.Length; j++)
                {
                    string current = articleWords[j].ToLowerInvariant();

                    if (Array.IndexOf(result, current, 0, count) == -1)
                    {
                        result[count] = current;
                        count++;
                    }
                }

                answer += count - oldCount;

                words[i] = new string[count];

                for (int j = 0; j < count; j++)
                {
                    words[i][j] = result[j];
                }
            }

            return answer;
        }
    }
}
