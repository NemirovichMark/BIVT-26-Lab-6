using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Text;

namespace Lab6
{
    public class Green
    {
        #region  place for your methods (2+)

        public string[] GetWords(string text)
        {
            MatchCollection matches = Regex.Matches(text, @"(?<![\p{L}\d])[\p{L}]+(?:[-'’][\p{L}]+)*(?![\p{L}\d])");

            string[] words = new string[matches.Count];

            for (int i = 0; i < matches.Count; i++)
            {
                words[i] = matches[i].Value;
            }
            return words;
        }

        public int CompareStrings(string str1, string str2)
        {
            string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюяabcdefghijklmnopqrstuvwxyz";

            int minLength = Math.Min(str1.Length, str2.Length);

            for (int i = 0; i < minLength; i++)
            {
                char ch1 = char.ToLower(str1[i]);
                char ch2 = char.ToLower(str2[i]);

                int pos1 = alphabet.IndexOf(ch1);
                int pos2 = alphabet.IndexOf(ch2);

                if (pos1 < pos2)
                    return -1;

                if (pos1 > pos2)
                    return 1;
            }

            if (str1.Length < str2.Length)
                return -1;

            if (str1.Length > str2.Length)
                return 1;

            return 0;
        }

        

        
    




    #endregion
        
        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer = null;
            
            // code here
            string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

            int[] count = new int[33];
            int total = 0;

            text = text.ToLower();

            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsLetter(text[i]))
                {
                    total++;
                }

                for (int j = 0; j < alphabet.Length; j++)
                {
                    if (text[i] == alphabet[j])
                    {
                        count[j]++;
                        break;
                    }
                }
            }

            if (total == 0)
            {
                return new (char, double)[0];
            }

            int different = 0;

            for (int i = 0; i < count.Length; i++)
            {
                if (count[i] > 0)
                {
                    different++;
                }
            }

            answer = new (char, double)[different];

            int k = 0;

            for (int i = 0; i < count.Length; i++)
            {
                if (count[i] > 0)
                {
                    answer[k] = (alphabet[i], (double)count[i] / total);
                    k++;
                }
            }
            
            // end

            return answer;
        }
        public char[] Task2(string text)
        {
            char[] answer = null;
            
            // code here
            string[] words = GetWords(text);
            

            char[] letters = new char[words.Length];
            int[] counts = new int[words.Length];

            int different = 0;

            
            for (int i = 0; i < words.Length; i++)
            {
                char letter = char.ToLower(words[i][0]);

                int index = -1;

                for (int j = 0; j < different; j++)
                {
                    if (letters[j] == letter)
                    {
                        index = j;
                        break;
                    }
                }

                if (index == -1)
                {
                    letters[different] = letter;
                    counts[different] = 1;
                    different++;
                }
                else
                {
                    counts[index]++;
                }
            }
            
            
            for (int i = 0; i < different - 1; i++)
            {
                for (int j = i + 1; j < different; j++)
                {
                    if (counts[i] < counts[j] ||
                        (counts[i] == counts[j] && letters[i] > letters[j]))
                    {
                        int tempCount = counts[i];
                        counts[i] = counts[j];
                        counts[j] = tempCount;

                        char tempLetter = letters[i];
                        letters[i] = letters[j];
                        letters[j] = tempLetter;
                    }
                }
            }

            answer = new char[different];

            for (int i = 0; i < different; i++)
            {
                answer[i] = letters[i];
            }
            
            // end

            return answer;
        }
        public string[] Task3(string text, string sequence)
        {
            string[] answer = null;
            
            // code here
            string[] words = GetWords(text);

            List<string> result = new List<string>();

            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Contains(sequence))
                {
                    if (!result.Contains(words[i]))
                    {
                        result.Add(words[i]);
                    }
                }
            }

            answer = result.ToArray();

            
            // end

            return answer;
        }
        public string[] Task4(string surnames)
        {
            // code here
            
            string[] answer = surnames.Split(',');

            for (int i = 0; i < answer.Length; i++)
            {
                answer[i] = answer[i].Trim();
            }

            for (int i = 0; i < answer.Length - 1; i++)
            {
                for (int j = 0; j < answer.Length - 1 - i; j++)
                {
                    if (CompareStrings(answer[j], answer[j + 1]) > 0)
                    {
                        string temp = answer[j];
                        answer[j] = answer[j + 1];
                        answer[j + 1] = temp;
                    }
                }
            }

            return answer;
        }
            
            

            
            // end

            
        
        public (int, double) Task5(char[][] symbols, out string[][] sentences)
        {
            (int, double) answer = (0, 0d);
            sentences = null;

            // code here
            
            sentences = new string[symbols.Length][];

            int max = 0;
            int total = 0;

            for (int i = 0; i < symbols.Length; i++)
            {
                List<string> result = new List<string>();
                StringBuilder current = new StringBuilder();

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    current.Append(symbols[i][j]);

                    if (symbols[i][j] == '.' ||
                        symbols[i][j] == '!' ||
                        symbols[i][j] == '?')
                    {
                        result.Add(current.ToString().Trim());
                        current.Clear();
                    }
                }

                sentences[i] = result.ToArray();

                int count = sentences[i].Length;

                total += count;

                if (count > max)
                {
                    max = count;
                }
            }

            double average = 0;

            if (symbols.Length > 0)
            {
                average = (double)total / symbols.Length;
            }

            answer = (max, average);


            // end
            
            return answer;
        }
    }
}