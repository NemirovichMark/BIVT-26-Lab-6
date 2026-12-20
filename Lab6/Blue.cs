using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)
        private string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new string[0];
            char[] separators = { ' ', ',', '.', '!', '?', ';', ':', '(', ')', '[', ']', '{', '}', '/', '\n', '\r', '\t', '"', '«', '»', '“', '”', '‘', '’' };
            string[] rawWords = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            string[] temp = new string[rawWords.Length];
            int count = 0;
            foreach (string raw in rawWords)
            {
                string word = raw.Trim('-', '\'');
                if (word.Length == 0) continue;
                bool isWord = true;
                for (int i = 0; i < word.Length; i++)
                {
                    char c = word[i];
                    if (!char.IsLetter(c) && c != '-' && c != '\'')
                    {
                        isWord = false;
                        break;
                    }
                }
                if (isWord)
                {
                    temp[count] = word;
                    count++;
                }
            }
            string[] words = new string[count];
            for (int i = 0; i < count; i++)
            {
                words[i] = temp[i];
            }
            return words;
        }
        private string[] GetNumbers(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new string[0];
            char[] separators = { ' ', '!', '?', ';', ':', '(', ')', '[', ']', '{', '}', '/', '\n', '\r', '\t' };
            string[] tokens = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            string[] numbers = new string[0];
            foreach (string token in tokens)
            {
                if (IsDigits(token))
                {
                    Array.Resize(ref numbers, numbers.Length + 1);
                    numbers[numbers.Length - 1] = token;
                }
            }
            return numbers;
        }
        private bool IsDigits(string s)
        {
            if (string.IsNullOrEmpty(s))
                return false;
            int start = (s[0] == '-' && s.Length > 1) ? 1 : 0;
            for (int i = start; i < s.Length; i++)
            {
                char c = s[i];
                if (!char.IsDigit(c) && c != '.' && c != ',')
                    return false;
            }
            return true;
        }
        private int Parse(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;
        
            bool negative = false;
            int i = 0;
        
            if (text[0] == '-')
            {
                negative = true;
                i = 1;
            }
            int result = 0;
            while (i < text.Length && char.IsDigit(text[i]))
            {
                result = result * 10 + (text[i] - '0');
                i++;
            }
            return negative ? -result : result;
        }
        #endregion
        
        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;
            // code here
            if (string.IsNullOrEmpty(text) || lineSize <= 0)
                return new string[0];
            string[] raw = text.Split(' ');
            string[] words = new string[0];
            for (int i = 0; i < raw.Length; i++)
            {
                if (raw[i].Length > 0)
                {
                    Array.Resize(ref words, words.Length + 1);
                    words[words.Length - 1] = raw[i];
                }
            }
            if (words.Length == 0)
                return new string[0];
            int lineCount = 1;
            int len = words[0].Length;
            for (int i = 1; i < words.Length; i++)
            {
                if (len + 1 + words[i].Length <= lineSize)
                    len += 1 + words[i].Length;
                else
                {
                    lineCount++;
                    len = words[i].Length;
                }
            }
            answer = new string[lineCount];
            int idx = 0;
            StringBuilder sb = new StringBuilder();
            sb.Append(words[0]);
            for (int i = 1; i < words.Length; i++)
            {
                if (sb.Length + 1 + words[i].Length <= lineSize)
                {
                    sb.Append(' ');
                    sb.Append(words[i]);
                }
                else
                {
                    answer[idx++] = sb.ToString();
                    sb.Clear();
                    sb.Append(words[i]);
                }
            }
            answer[idx] = sb.ToString();
            // end
            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;
            // code here
            if (string.IsNullOrEmpty(text))
                return "";
            bool[] remove = new bool[text.Length];
            int i = 0;
            while (i < text.Length)
            {
                if (char.IsLetter(text[i]) || text[i] == '-' || text[i] == '\'')
                {
                    int start = i;
                    while (i < text.Length &&
                          (char.IsLetter(text[i]) ||
                           text[i] == '-' || text[i] == '\''))
                    {
                        i++;
                    }
                    string word = text.Substring(start, i - start);
                    if (word.Contains(sequence))
                    {
                        int left = start;
                        int right = i;
                        while (left > 0 &&
                               char.IsPunctuation(text[left - 1]) &&
                               text[left - 1] != '.' &&
                               text[left - 1] != '!' &&
                               text[left - 1] != '?')
                        {
                            left--;
                        }
                        while (right < text.Length &&
                               char.IsPunctuation(text[right]) &&
                               text[right] != '.' &&
                               text[right] != '!' &&
                               text[right] != '?')
                        {
                            right++;
                        }
        
                        for (int j = left; j < right; j++)
                            remove[j] = true;
                    }
                }
                else
                {
                    i++;
                }
            }
            StringBuilder result = new StringBuilder();
            for (int j = 0; j < text.Length; j++)
            {
                if (!remove[j])
                    result.Append(text[j]);
            }
            answer = Regex.Replace(result.ToString(), @"\s+", " ").Trim();
            // end
            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;
            // code here
            string[] words = GetWords(text);
            if (words.Length == 0)
                return new (char, double)[0];
            char[] letters = new char[words.Length];
            int[] counts = new int[words.Length];
            int count = 0;
            foreach (string word in words)
            {
                char letter = char.ToLower(word[0]);
                int index = 0;
                while (index < count && letters[index] != letter)
                    index++;
                if (index == count)
                {
                    letters[count] = letter;
                    counts[count] = 1;
                    count++;
                }
                else
                {
                    counts[index]++;
                }
            }
            answer = new (char, double)[count];
            for (int i = 0; i < count; i++)
            {
                answer[i] = (letters[i], (double)counts[i] / words.Length);
            }
            for (int i = 0; i < count - 1; i++)
            {
                for (int j = 0; j < count - i - 1; j++)
                {
                    if (answer[j].Item2 < answer[j + 1].Item2 ||
                        (answer[j].Item2 == answer[j + 1].Item2 && answer[j].Item1 > answer[j + 1].Item1))
                    {
                        var temp = answer[j];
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
            int[] wordCounts = new int[symbols.Length];
            int totalWords = 0;
            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null || symbols[i].Length == 0)
                {
                    words[i] = new string[0];
                    continue;
                }
                string[] playerWords = new string[0];
                StringBuilder sb = new StringBuilder();
                for (int j = 0; j < symbols[i].Length; j++)
                {
                    char c = symbols[i][j];
                    if (char.IsLetter(c))
                    {
                        sb.Append(c);
                    }
                    else
                    {
                        if (sb.Length > 0)
                        {
                            Array.Resize(ref playerWords, playerWords.Length + 1);
                            playerWords[playerWords.Length - 1] = sb.ToString();
                            sb.Clear();
                        }
                    }
                }
                if (sb.Length > 0)
                {
                    Array.Resize(ref playerWords, playerWords.Length + 1);
                    playerWords[playerWords.Length - 1] = sb.ToString();
                    sb.Clear();
                }
                words[i] = playerWords;
                wordCounts[i] = playerWords.Length;
                totalWords += playerWords.Length;
            }
            if (totalWords == 0)
                return 0;
            int maxWords = 0;
            for (int i = 0; i < wordCounts.Length; i++)
                if (wordCounts[i] > maxWords)
                    maxWords = wordCounts[i];
            int[] sortedCounts = new int[wordCounts.Length];
            for (int i = 0; i < wordCounts.Length; i++)
                sortedCounts[i] = wordCounts[i];
            for (int i = 0; i < sortedCounts.Length - 1; i++)
            {
                for (int j = 0; j < sortedCounts.Length - i - 1; j++)
                {
                    if (sortedCounts[j] > sortedCounts[j + 1])
                    {
                        int temp = sortedCounts[j];
                        sortedCounts[j] = sortedCounts[j + 1];
                        sortedCounts[j + 1] = temp;
                    }
                }
            }
            double median;
            int n = sortedCounts.Length;
            if (n % 2 == 1)
                median = sortedCounts[n / 2];
            else
                median = (sortedCounts[n / 2 - 1] + sortedCounts[n / 2]) / 2.0;
        
            answer = maxWords - median;
            // end
            return answer;
        }
    }
}
