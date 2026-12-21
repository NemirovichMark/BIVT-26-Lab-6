using System;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)
        private bool IsLetter(char c)
        {
            bool isRus = ((c >= 'а' && c <= 'я') || (c >= 'А' && c <= 'Я') || c == 'ё' || c == 'Ё');
            bool isEng = ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'));
            bool isExtLatin = (c >= '\u00C0' && c <= '\u024F') || (c >= '\u1E00' && c <= '\u1EFF');
            return isRus || isEng || isExtLatin;
        }
        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new string[0];
            }
            char[] punctuation = { ' ', ',', '.', '!', '?', ';', ':', '-', '—', '–', '(', ')', '"', '«', '»', '\n', '\r', '\t' };
            string[] rawWords = text.Split(' ');
            string[] tempWords = new string[rawWords.Length];
            int wordCount = 0;

            for (int i = 0; i < rawWords.Length; i++)
            {
                string clean = rawWords[i].Trim(punctuation);
                if (clean.Length > 0 && IsLetter(clean[0]))
                {
                    tempWords[wordCount] = clean;
                    wordCount++;
                }
            }

            string[] result = new string[wordCount];
            for (int i = 0; i < wordCount; i++)
            {
                result[i] = tempWords[i];
            }
            return result;
        }
        public string[] GetNumbers(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new string[0];
            char[] trimChars = { ' ', ',', '!', '?', ';', ':', '—', '–', '(', ')', '"', '«', '»', '\n', '\r', '\t' };
            string[] rawWords = text.Split(' ');
            string[] tempNumbers = new string[rawWords.Length];
            int count = 0;
            for (int i = 0; i < rawWords.Length; i++)
            {
                string token = rawWords[i].Trim(trimChars).TrimEnd('.');
                if (token.Length == 0)
                { 
                    continue;
                }
                int startIndex = 0;
                if (token[0] == '-')
                {
                    if (token.Length == 1)
                        continue;
                    startIndex = 1;
                }

                bool isValidNumber = true;
                int separatorsCount = 0;
                for (int j = startIndex; j < token.Length; j++)
                {
                    char c = token[j];
                    bool isDigit = (c >= '0' && c <= '9');

                    if (isDigit)
                    {
                        continue;
                    }
                    else if ((c == '.' || c == ',') && j > startIndex && j < token.Length - 1)
                    {
                        separatorsCount++;
                        if (separatorsCount > 1)
                        {
                            isValidNumber = false;
                            break;
                        }
                    }
                    else
                    {
                        isValidNumber = false;
                        break;
                    }
                }
                if (isValidNumber)
                {
                    tempNumbers[count] = token;
                    count++;
                }
            }
            string[] result = new string[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = tempNumbers[i];
            }

            return result;
        }

        public int Parse(string text)
        {
            if (string.IsNullOrEmpty(text))
            { 
                return 0;
            }
            int index = 0;
            int sign = 1;
            if (text[0] == '-')
            {
                sign = -1;
                index = 1;
            }
            int number = 0;
            for (int i = index; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '.' || c == ',')
                    break;

                if (c >= '0' && c <= '9')
                {
                    int digit = c - '0';
                    number = number * 10 + digit;
                }
            }
            return number * sign;
        }
#endregion

                public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            string[] words = text.Split(' ');
            string[] temp = new string[words.Length];
            string currentLine = words[0];
            int cnt = 0;
            for (int i = 1; i < words.Length; i++)
            {
                if (currentLine.Length + 1 + words[i].Length <= lineSize)
                {
                    currentLine = currentLine + " " + words[i];
                }
                else
                {
                    temp[cnt] = currentLine;
                    cnt++;
                    currentLine = words[i];
                }
            }
            temp[cnt] = currentLine;
            cnt++;
            answer = new string[cnt];
            for (int i = 0; i < cnt; i++)
            {
                answer[i] = temp[i];
            }
            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;

            // code here
            string[] words = text.Split(' ');
            string[] result = new string[words.Length];
            int cnt = 0;
            char[] endpunct = { '.', '?', '!' };

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i];
                bool contains = word.Contains(sequence);
                if (contains == true)
                {
                    char lastchar = word[word.Length - 1];
                    bool endofsentence = false;
                    for (int j = 0; j < endpunct.Length; j++)
                    {
                        if (lastchar == endpunct[j])
                        {
                            endofsentence = true;
                            break;
                        }
                    }
                    if (endofsentence && cnt > 0)
                    {
                        result[cnt - 1] += " " + lastchar;
                    }
                }
                else
                {
                    result[cnt] = word;
                    cnt++;
                }
            }
            answer = "";
            for (int i = 0; i < cnt; i++)
            {
                if (i > 0)
                {
                    answer += " "; 
                }
                answer += result[i];
            }
            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;

            // code here
            string[] words = GetWords(text);
            if (words.Length == 0)
            {
                return new (char, double)[0];
            }
            char[] letters = new char[words.Length];
            int[] counts = new int[words.Length];
            int uniquecount = 0;
            for (int i = 0; i < words.Length; i++)
            {
                char firstletter = words[i].ToLower()[0];
                int foundindex = -1;
                for (int j = 0; j < uniquecount; j++)
                {
                    if (letters[j]  == firstletter)
                    {
                        foundindex = j;
                        break;
                    }
                }
                if (foundindex != -1)
                {
                    counts[foundindex]++;
                }
                else
                {
                    letters[uniquecount] = firstletter;
                    counts[uniquecount] = 1;
                    uniquecount++;
                }
            }
            answer = new (char, double)[uniquecount];
            for (int i = 0; i < uniquecount; i++)
            {
                double share = (double)counts[i] / words.Length;
                answer[i] = (letters[i], share);
            }
            for (int i = 0; i < answer.Length - 1; i++)
            {
                for (int j = 0; j < answer.Length - 1 - i; j++)
                {
                    bool needSwap = false;
                    if (answer[j].Item2 < answer[j + 1].Item2)
                    {
                        needSwap = true;
                    }
                    else if (answer[j].Item2 == answer[j + 1].Item2 && answer[j].Item1 > answer[j + 1].Item1)
                    {
                        needSwap = true;
                    }

                    if (needSwap)
                    {
                        (char, double) temp = answer[j];
                        answer[j] = answer[j + 1];
                        answer[j + 1] = temp;
                    }
                }
            }
            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;

            // code here
            string[] numbers = GetNumbers(text);
            for (int i = 0; i < numbers.Length; i++)
            {
                answer += Parse(numbers[i]);
            }
            // end

            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here
            if (symbols == null || symbols.Length == 0)
            {
                words = new string[0][];
                return 0;
            }
            words = new string[symbols.Length][];
            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null || symbols[i].Length == 0)
                {
                    words[i] = new string[0];
                    continue;
                }
                string[] playerTempWords = new string[symbols[i].Length];
                int playerWordCount = 0;
                string currentWord = "";
                for (int j = 0; j < symbols[i].Length; j++)
                {
                    char c = symbols[i][j];
                    if (IsLetter(c))
                    {
                        currentWord += c;
                    }
                    else
                    {
                        if (currentWord.Length > 0)
                        {
                            playerTempWords[playerWordCount] = currentWord;
                            playerWordCount++;
                            currentWord = "";
                        }
                    }
                }
                if (currentWord.Length > 0)
                {
                    playerTempWords[playerWordCount] = currentWord;
                    playerWordCount++;
                }
                words[i] = new string[playerWordCount];
                for (int j = 0; j < playerWordCount; j++)
                {
                    words[i][j] = playerTempWords[j];
                }
            }
            int playersCount = words.Length;
            int[] scores = new int[playersCount];
            for (int i = 0; i < playersCount; i++)
            {
                scores[i] = words[i].Length;
            }
            Array.Sort(scores);
            int maxScore = scores[playersCount - 1];
            double median = 0;
            if (playersCount % 2 == 1)
            {
                median = scores[playersCount / 2];
            }
            else
            {
                median = (scores[playersCount / 2 - 1] + scores[playersCount / 2]) / 2.0;
            }
            answer = maxScore - median;
            // end

            return answer;
        }
    }
}
