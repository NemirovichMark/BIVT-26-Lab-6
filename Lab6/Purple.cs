using System;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)
        static string Reverse(string text, int start, int end)
        {
            char[] chars = text.ToCharArray();
            for (int i = start; i <= end; ++i)
            {
                int ind_word_start, ind_word_end;
                if (char.IsLetter(text[i]))
                    ind_word_start = i;
                else
                    continue;
                while (i + 1 <= end && char.IsLetter(text[i + 1]) || text[i + 1] == '-' || text[i + 1] == '\'')
                    ++i;
                ind_word_end = i;
                bool hasDigitBefore = ind_word_start > 0 && char.IsDigit(text[ind_word_start - 1]);
                if (!hasDigitBefore)
                {
                    for (int j = ind_word_start; j <= ind_word_end; ++j)
                    {
                        chars[j] = text[ind_word_start + ind_word_end - j];
                    }
                }
            }
            return new string(chars);
        }

        static string AddSpaces(string input, int lineSize)
        {
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length <= 1) return input;
            int gaps = words.Length - 1;
            int totalSpaces = (lineSize - input.Length) + gaps;
            int baseSpaces = totalSpaces / gaps;
            int extraSpaces = totalSpaces % gaps;
            string result = "";
            for (int i = 0; i < gaps; ++i)
            {
                result += words[i];
                result += new string(' ', baseSpaces);
                if (i < extraSpaces)
                {
                    result += " ";
                }
            }
            result += words[words.Length - 1];
            return result;
        }
        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (n <= 0) return new char[0];
            char[] unmatchedCodes = new char[n];
            int index = 0;

            for (int code = 32; code <= 126 && index < n; ++code)
            {
                char symbol = (char)code;
                if (!text.Contains(symbol))
                {
                    unmatchedCodes[index] = symbol;
                    ++index;
                }
            }

            if (unmatchedCodes[^1] == '\0')
                return null;

            return unmatchedCodes;
        }
        static string FindMostFrequentPair(string text)
        {
            int maxx = int.MinValue;
            string MostFrequentPair = "";
            for (int i = 0; i < text.Length - 1; ++i)
            {
                string current_pair = text[i].ToString() + text[i + 1].ToString();
                if (!Char.IsLetter(text[i]) || !Char.IsLetter(text[i + 1]))
                    continue;
                int count = 0;
                for (int j = 0; j < text.Length - 1; ++j)
                {
                    string current_pair2 = text[j].ToString() + text[j + 1].ToString();
                    if (!Char.IsLetter(text[j]) || !Char.IsLetter(text[j + 1]))
                        continue;
                    if (current_pair2 == current_pair)
                    {
                        count += 1;
                    }
                }
                if (count > maxx)
                {
                    maxx = count;
                    MostFrequentPair = current_pair;
                }
            }
            return MostFrequentPair;
        }
        public string[] GetWords(string text)
        {
            var matches = Regex.Matches(text, @"(?<!\d|\p{L})[\p{L}\-\']+(?!\d|\p{L})");
            string[] words = new string[matches.Count];
            for (int i = 0; i < matches.Count; i++)
            {
                words[i] = matches[i].Value;
            }
            return words;
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;
            
            // code here
            answer = Reverse(text, 0, text.Length - 1);
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int count_rows = 0;
            int currentLen = 0;
            for (int ind = 0; ind < words.Length; ++ind)
            {
                if (currentLen == 0)
                {
                    currentLen = words[ind].Length;
                }
                else if (currentLen + 1 + words[ind].Length <= lineSize)
                {
                    currentLen += 1 + words[ind].Length;
                }
                else
                {
                    count_rows += 1;
                    currentLen = words[ind].Length;
                }
            }
            if (currentLen > 0) count_rows += 1;
            answer = new string[count_rows];
            string currentLine = "";
            int row = 0;
            for (int ind = 0; ind < words.Length; ++ind)
            {
                if (currentLine == "")
                {
                    currentLine = words[ind];
                }
                else if (currentLine.Length + 1 + words[ind].Length <= lineSize)
                {
                    currentLine += " " + words[ind];
                }
                else
                {
                    answer[row] = AddSpaces(currentLine, lineSize);
                    row += 1;
                    currentLine = words[ind];
                }
            }
            if (currentLine != "")
                answer[row] = currentLine;
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            string[] pairs = new string[text.Length];
            int[] counts = new int[text.Length];
            int uniqueCount = 0;

            for (int i = 0; i < text.Length - 1; ++i)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string pair = text[i..(i + 2)];
                    if (!pairs.Contains(pair))
                    {
                        pairs[uniqueCount] = pair;
                        counts[uniqueCount] = Regex.Count(text, pair);
                        ++uniqueCount;
                    }
                }
            }

            pairs = pairs[..uniqueCount];
            counts = counts[..uniqueCount];

            for (int i = 0; i < uniqueCount - 1; ++i)
            {
                for (int j = 0; j < uniqueCount - i - 1; ++j)
                {
                    if (counts[j] < counts[j + 1])
                    {
                        (counts[j], counts[j + 1]) = (counts[j + 1], counts[j]);
                        (pairs[j], pairs[j + 1]) = (pairs[j + 1], pairs[j]);
                    }
                }
            }

            int limit = Math.Min(n, uniqueCount);
            table = new (string, char)[limit];
            char[] unmatchedCodes = GetUnmatchedCodes(text, limit);
            answer = text;

            for (int i = 0; i < limit; ++i)
            {
                answer = answer.Replace(pairs[i], unmatchedCodes[i].ToString());
                table[i] = (pairs[i], unmatchedCodes[i]);
            }
            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            string[] words = GetWords(text);
            int[,] counts = new int[20, 2];

            foreach (string word in words)
            {
                int syllables = Regex.Count(word, @"[AEIOUYaeiouyАЕЁИОУЫЭЮЯаеёиоуыэюя]");
                if (syllables == 0) counts[0, 1]++;
                else counts[syllables - 1, 1]++;
            }

            int maxSyllables;
            for (maxSyllables = 20; maxSyllables > 1; maxSyllables--)
            {
                if (counts[maxSyllables - 1, 1] != 0) break;
            }

            answer = new int[maxSyllables, 2];
            for (int i = 0; i < maxSyllables; i++)
            {
                answer[i, 0] = i + 1;
                answer[i, 1] = counts[i, 1];
            }

            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            texts = new string[symbols.Length];
            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null) continue;

                string fullText = string.Concat(symbols[i]);
                texts[i] = Regex.Replace(fullText, @"(?<=[.!?]) ", Environment.NewLine);

                string[] currentWords = GetWords(fullText.ToLower());
                if (words[i] == null) words[i] = new string[0];

                foreach (string s in currentWords)
                {
                    if (string.IsNullOrEmpty(s)) continue;

                    if (!words[i].Contains(s))
                    {
                        answer++;
                        words[i] = words[i].Append(s).ToArray();
                    }
                }
            }
            // end

            return answer;
        }
    }
}
