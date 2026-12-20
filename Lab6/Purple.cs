using System;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)
        public bool IsWordChar(char ch)
        {
            return char.IsLetterOrDigit(ch) || ch == '-' || ch == '\'' || ch == '`';
        }
        public bool IsWord(string value)
        {
            bool foundLetter = false;
            foreach (char ch in value)
            {
                if (char.IsDigit(ch))
                {
                    return false;
                }
                if (char.IsLetter(ch))
                {
                    foundLetter = true;
                }
            }
            return foundLetter;
        }
        public string[] GetWords(string source)
        {
            string[] result = new string[0];
            int pos = 0;
            while (pos < source.Length)
            {
                if (IsWordChar(source[pos]))
                {
                    int begin = pos;
                    while (pos < source.Length && IsWordChar(source[pos]))
                    {
                        pos++;
                    }
                    string segment = source.Substring(begin, pos - begin);
                    if (IsWord(segment))
                    {
                        Array.Resize(ref result, result.Length + 1);
                        result[result.Length - 1] = segment;
                    }
                }
                else pos++;
            }
            return result;
        }
        public string Reverse(string source, int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex >= source.Length || fromIndex > toIndex)
            {
                return null;
            }
            char[] buffer = source.ToCharArray();
            Array.Reverse(buffer, fromIndex, toIndex - fromIndex + 1);
            return new string(buffer);
        }
        public string AddSpaces(string rawLine, int targetWidth)
        {
            string[] tokens = rawLine.Split(' ');
            if (tokens.Length == 1 || rawLine.Length >= targetWidth)
            {
                return rawLine;
            }
            int charSum = 0;
            foreach (string token in tokens)
            {
                charSum += token.Length;
            }
            int slots = tokens.Length - 1;
            int totalPad = targetWidth - charSum;
            string output = "";
            for (int idx = 0; idx < tokens.Length; idx++)
            {
                output += tokens[idx];
                if (idx < slots)
                {
                    int padSize = totalPad / slots;
                    if (idx < totalPad % slots)
                    {
                        padSize++;
                    }
                    output += new string(' ', padSize);
                }
            }
            return output;
        }
        public char[] GetUnmatchedCodes(string source, int limit)
        {
            char[] symbols = new char[0];
            for (int code = 32; code <= 126 && symbols.Length < limit; code++)
            {
                if (source.IndexOf((char)code) < 0)
                {
                    Array.Resize(ref symbols, symbols.Length + 1);
                    symbols[symbols.Length - 1] = (char)code;
                }
            }
            return symbols;
        }
        public int SlogCount(string term)
        {
            int vowels = 0;
            foreach (char ch in term)
            {
                if ("аеёиоуыэюяaeiouy".IndexOf(char.ToLower(ch)) >= 0)
                {
                    vowels++;
                }
            }
            if (vowels == 0) vowels = 1;
            return vowels;
        }

        public bool IsEnd(char ch)
        {
            return ch == '.' || ch == '!' || ch == '?';
        }
        public string[] GetSentences(string source)
        {
            string[] items = new string[0];
            string acc = "";
            for (int idx = 0; idx < source.Length; idx++)
            {
                acc += source[idx];
                if (IsSentenceEnd(source, idx) && (idx == source.Length - 1 || !IsEnd(source[idx + 1])))
                {
                    acc = acc.Trim();
                    if (acc != "")
                    {
                        Array.Resize(ref items, items.Length + 1);
                        items[items.Length - 1] = acc;
                    }
                    acc = "";
                }
            }
            acc = acc.Trim();
            if (acc != "")
            {
                Array.Resize(ref items, items.Length + 1);
                items[items.Length - 1] = acc;
            }
            return items;
        }
        public bool IsSentenceEnd(string source, int idx)
        {
            if (!IsEnd(source[idx]))
            {
                return false;
            }
            if (source[idx] == '.' && idx > 0 && idx + 1 < source.Length && char.IsDigit(source[idx - 1]) && char.IsDigit(source[idx + 1]))
            {
                return false;
            }
            return true;
        }
        #endregion

        public string Task1(string inputText)
        {
            string outputText = null;

            // code here
            outputText = inputText;
            int cursor = 0;
            while (cursor < outputText.Length)
            {
                if (IsWordChar(outputText[cursor]))
                {
                    int startPos = cursor;
                    while (cursor < outputText.Length && IsWordChar(outputText[cursor]))
                    {
                        cursor++;
                    }
                    if (IsWord(outputText.Substring(startPos, cursor - startPos)))
                    {
                        outputText = Reverse(outputText, startPos, cursor - 1);
                    }
                }
                else cursor++;
            }
            // end

            return outputText;
        }
        public string[] Task2(string inputText, int width)
        {
            string[] outputLines = null;

            // code here
            if (width <= 0)
            {
                return null;
            }
            string[] parts = inputText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string[] builtLines = new string[0];
            string currentLine = "";
            foreach (string entry in parts)
            {
                if (currentLine == "")
                {
                    currentLine = entry;
                }
                else if (currentLine.Length + 1 + entry.Length <= width)
                {
                    currentLine += " " + entry;
                }
                else
                {
                    Array.Resize(ref builtLines, builtLines.Length + 1);
                    builtLines[builtLines.Length - 1] = currentLine;
                    currentLine = entry;
                }
            }
            if (currentLine != "")
            {
                Array.Resize(ref builtLines, builtLines.Length + 1);
                builtLines[builtLines.Length - 1] = currentLine;
            }
            for (int row = 0; row < builtLines.Length - 1; row++)
            {
                builtLines[row] = AddSpaces(builtLines[row], width);
            }
            outputLines = builtLines;
            // end

            return outputLines;
        }
        public string Task3(string inputText, int countLimit, out (string, char)[] mapping)
        {
            string resultText = null;
            mapping = null;

            // code here
            if (countLimit < 0)
            {
                return null;
            }
            string[] bigrams = new string[0];
            int[] frequencies = new int[0];
            for (int idx = 0; idx < inputText.Length - 1; idx++)
            {
                if (char.IsLetter(inputText[idx]) && char.IsLetter(inputText[idx + 1]))
                {
                    string bigram = inputText.Substring(idx, 2);
                    int foundIdx = Array.IndexOf(bigrams, bigram);
                    if (foundIdx == -1)
                    {
                        Array.Resize(ref bigrams, bigrams.Length + 1);
                        Array.Resize(ref frequencies, frequencies.Length + 1);
                        bigrams[bigrams.Length - 1] = bigram;
                        frequencies[frequencies.Length - 1] = 1;
                    }
                    else
                    {
                        frequencies[foundIdx]++;
                    }
                }
            }
            char[] replacements = GetUnmatchedCodes(inputText, countLimit);
            int pairCount = Math.Min(countLimit, Math.Min(bigrams.Length, replacements.Length));
            mapping = new (string, char)[pairCount];
            resultText = inputText;
            for (int step = 0; step < pairCount; step++)
            {
                int topIdx = 0;
                for (int scan = 1; scan < bigrams.Length; scan++)
                {
                    if (frequencies[scan] > frequencies[topIdx])
                    {
                        topIdx = scan;
                    }
                }
                mapping[step] = (bigrams[topIdx], replacements[step]);
                resultText = resultText.Replace(bigrams[topIdx], replacements[step].ToString());
                frequencies[topIdx] = -1;
            }
            // end

            return resultText;
        }
        public int[,] Task4(string inputText)
        {
            int[,] stats = null;

            // code here
            string[] lexicon = GetWords(inputText);
            int maxSyllables = 0;
            foreach (string entry in lexicon)
            {
                int syl = SlogCount(entry);
                if (syl > maxSyllables)
                {
                    maxSyllables = syl;
                }
            }

            stats = new int[maxSyllables, 2];
            for (int row = 0; row < maxSyllables; row++)
            {
                stats[row, 0] = row + 1;
            }

            foreach (string entry in lexicon)
            {
                stats[SlogCount(entry) - 1, 1]++;
            }
            // end

            return stats;
        }

        public int Task5(char[][] chunks, ref string[][] dictionary, out string[] parsedTexts)
        {
            int addedCount = 0;
            parsedTexts = null;

            // code here
            if (chunks.Length != dictionary.Length)
            {
                return 0;
            }
            parsedTexts = new string[chunks.Length];
            for (int docIdx = 0; docIdx < chunks.Length; docIdx++)
            {
                string doc = new string(chunks[docIdx]);
                parsedTexts[docIdx] = string.Join(Environment.NewLine, GetSentences(doc));
                string[] bucket = dictionary[docIdx];
                foreach (string word in GetWords(doc))
                {
                    string normalized = word.ToLower();
                    if (Array.IndexOf(bucket, normalized) == -1)
                    {
                        Array.Resize(ref bucket, bucket.Length + 1);
                        bucket[bucket.Length - 1] = normalized;
                        addedCount++;
                    }
                }
                dictionary[docIdx] = bucket;
            }
            // end

            return addedCount;
        }
    }
}
