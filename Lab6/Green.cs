using System;

namespace Lab6
{
    public class Green
    {
        #region  place for your methods (2+)


        #endregion

        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return new string[0];

            string[] words = new string[text.Length];
            int count = 0;
            string word = "";
            bool hasDigit = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (char.IsLetterOrDigit(c))
                {
                    word += c;

                    if (char.IsDigit(c))
                        hasDigit = true;
                }
                else if ((c == '-' || c == '\'') &&
                         word.Length > 0 &&
                         i + 1 < text.Length &&
                         char.IsLetterOrDigit(text[i + 1]))
                {
                    word += c;
                }
                else
                {
                    if (word.Length > 0 && !hasDigit)
                    {
                        words[count] = word;
                        count++;
                    }

                    word = "";
                    hasDigit = false;
                }
            }

            if (word.Length > 0 && !hasDigit)
            {
                words[count] = word;
                count++;
            }

            Array.Resize(ref words, count);

            return words;
        }
        public int CompareStrings(string str1, string str2)
        {
            int length;

            if (str1.Length < str2.Length)
                length = str1.Length;
            else
                length = str2.Length;

            for (int i = 0; i < length; i++)
            {
                if (str1[i] < str2[i])
                    return -1;

                if (str1[i] > str2[i])
                    return 1;
            }

            if (str1.Length < str2.Length)
                return -1;

            if (str1.Length > str2.Length)
                return 1;

            return 0;
        }
        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer = null;

            // code here
            if (string.IsNullOrEmpty(text))
                return answer;

            string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

            int[] counts = new int[alphabet.Length];
            int total = 0;
            int count = 0;

            text = text.ToLowerInvariant();

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                    total++;

                int index = alphabet.IndexOf(c);

                if (index >= 0)
                    counts[index]++;
            }

            answer = new (char, double)[alphabet.Length];

            for (int i = 0; i < alphabet.Length; i++)
            {
                if (counts[i] > 0)
                {
                    answer[count] = (alphabet[i], (double)counts[i] / total);
                    count++;
                }
            }

            Array.Resize(ref answer, count);

            // end
            // end

            return answer;
        }
        public char[] Task2(string text)
        {
            char[] answer = null;

            // code here
            if (string.IsNullOrEmpty(text))
                return answer;

            string[] words = GetWords(text.ToLowerInvariant());

            char[] letters = new char[words.Length];
            int[] counts = new int[words.Length];
            int count = 0;

            foreach (string word in words)
            {
                char first = word[0];
                int index = -1;

                for (int i = 0; i < count; i++)
                {
                    if (letters[i] == first)
                    {
                        index = i;
                        break;
                    }
                }

                if (index == -1)
                {
                    letters[count] = first;
                    counts[count] = 1;
                    count++;
                }
                else
                {
                    counts[index]++;
                }
            }

            for (int i = 0; i < count; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    if (counts[j] > counts[i] ||
                        (counts[j] == counts[i] && letters[j] < letters[i]))
                    {
                        char tempLetter = letters[i];
                        letters[i] = letters[j];
                        letters[j] = tempLetter;

                        int tempCount = counts[i];
                        counts[i] = counts[j];
                        counts[j] = tempCount;
                    }
                }
            }

            Array.Resize(ref letters, count);
            answer = letters;

            // end

            return answer;
        }
        public string[] Task3(string text, string sequence)
        {
            string[] answer = null;

            // code here

            if (string.IsNullOrEmpty(text) ||
        string.IsNullOrEmpty(sequence))
                return answer;

            string[] words = GetWords(text);
            answer = new string[words.Length];
            int count = 0;

            foreach (string word in words)
            {
                if (word.Contains(sequence))
                {
                    bool exists = false;

                    for (int i = 0; i < count; i++)
                    {
                        if (answer[i] == word)
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (!exists)
                    {
                        answer[count] = word;
                        count++;
                    }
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
            if (string.IsNullOrEmpty(surnames))
                return answer;

            answer = surnames.Split(',');

            for (int i = 0; i < answer.Length; i++)
            {
                answer[i] = answer[i].Trim();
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
                return answer;

            sentences = new string[symbols.Length][];

            int max = 0;
            int total = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null)
                {
                    sentences[i] = new string[0];
                    continue;
                }

                string[] result = new string[symbols[i].Length];
                int count = 0;
                string sentence = "";

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    char c = symbols[i][j];
                    sentence += c;

                    if (c == '.' && j > 0 &&
                        j + 1 < symbols[i].Length &&
                        char.IsDigit(symbols[i][j - 1]) &&
                        char.IsDigit(symbols[i][j + 1]))
                    {
                        continue;
                    }

                    if (c == '.' || c == '!' || c == '?')
                    {
                        sentence = sentence.Trim();

                        if (sentence.Length > 0)
                        {
                            result[count] = sentence;
                            count++;
                        }

                        sentence = "";
                    }
                }

                Array.Resize(ref result, count);

                sentences[i] = result;
                total += count;

                if (count > max)
                    max = count;
            }

            answer = (max, (double)total / symbols.Length);
            // end

            return answer;
        }
    }
}
