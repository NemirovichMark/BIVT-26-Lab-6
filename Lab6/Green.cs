using System;
using System.Text.RegularExpressions;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace Lab6
{
    public class Green  
    {
        #region  place for your methods (2+)
        public string[] GetWords(string text)
        {
            return Regex.Matches(text, @"[\p{L}\d]+(?:[-`'\u2018\u2019][\p{L}\d]+)*")
                .Select(match => match.Value)
                .ToArray();
        }
        public int CompareStrings(string str1, string str2)
        {
            string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            int minLength = Math.Min(str1.Length, str2.Length);
            for (int i = 0; i < minLength; i++)
            {
                char c1 = char.ToLowerInvariant(str1[i]);
                char c2 = char.ToLowerInvariant(str2[i]);
                int index1 = alphabet.IndexOf(c1);
                int index2 = alphabet.IndexOf(c2);
                if (index1 == -1 || index2 == -1)
                {
                    if (c1 > c2) return 1;
                    if (c1 < c2) return -1;
                }
                else
                {
                    if (index1 > index2) return 1;
                    if (index1 < index2) return -1;
                }
            }
            if (str1.Length > str2.Length) return 1;
            if (str1.Length < str2.Length) return -1;
            return 0;
        }
        #endregion
        
        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer = null;
            
            // code here
            string letters = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            text = text.ToLowerInvariant();
            int totalLetters = text.Count(c => char.IsLetter(c));
            answer = letters
                .Where(c => text.Contains(c))
                .Select(c => (
                    c,
                    (double)text.Count(x => x == c) / totalLetters
                ))
                .ToArray();
            // end

            return answer;
        }
        public char[] Task2(string text)
        {
            char[] answer = null;
            
            // code here
            string[] words = GetWords(text.ToLowerInvariant())
                .Where(word => char.IsLetter(word[0]))
                .ToArray();
            answer = words
                .GroupBy(word => word[0])
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.Key)
                .Select(group => group.Key)
                .ToArray();
            // end

            return answer;
            
        }
        public string[] Task3(string text, string sequence)
        {
            string[] answer = null;
            
            // code here
            answer = GetWords(text)
                .Where(word => word.Contains(sequence))
                .Distinct()
                .ToArray();
            
            // end

            return answer;
        }
        public string[] Task4(string surnames)
        {
            string[] answer = null;
            
            // code here
            answer = surnames.Split(',')
                .Select(s => s.Trim())
                .ToArray();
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
            sentences = symbols
                .Select(message => Regex.Matches(
                        new string(message),
                        @"[\s\S]*?(?:[!?]+|\.(?!\d))[!?]*"
                    )
                    .Select(match => match.Value.Trim())
                    .Where(sentence => sentence.Length > 0)
                    .ToArray())
                .ToArray();
            if (sentences.Length > 0)
            {
                int[] counts = sentences
                    .Select(message => message.Length)
                    .ToArray();
                answer = (counts.Max(), counts.Average());
            }
            // end
            
            return answer;
        }
    }
}