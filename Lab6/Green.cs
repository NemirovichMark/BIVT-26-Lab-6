using System;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Green
    {

        #region
        //public static string GetRussianAlphabet()
        //{
        //    string alphabet = "";
        //    for (char letter = 'а'; letter <= 'я'; letter++)
        //    {
        //        alphabet += letter;
        //        if (letter == 'е')
        //        {
        //            alphabet += 'ё';
        //        }
        //    }
        //    return alphabet;
        //}

        //public string[] GetWords(string text)
        //{
        //    string[] words = new string[text.Length];
        //    int count = 0;
        //    string word = "";
        //    foreach (char letter in text)
        //    {
        //        if (char.IsLetter(letter)
        //            || letter == '`' 
        //            || letter == '-'
        //           )
        //        {
        //            word += letter;
        //        }
        //        else if (word.Length>0)
        //        {
        //            words[count] = word;
        //            count++;
        //            word = "";
        //        }
        //    }

        //    if (word.Length > 0)
        //    {
        //        words[count] = word;
        //        count++;
        //    }
        //    Array.Resize(ref words, count);
        //    return words;
        //}
        //int CompareStrings(string str1, string str2)
        //{
        //    string alphabet = GetRussianAlphabet() + "abcdefghijklmnopqrstuvwxyz";

        //    for (int i = 0; i<str1.Length && i < str2.Length; i++)
        //    {
        //        char first = char.ToLower(str1[i]);
        //        char second = char.ToLower(str2[i]);
        //        if (first == second)
        //            continue;
        //        int firstpos = alphabet.IndexOf(first);
        //        int secondpos = alphabet.IndexOf(second);

        //        if (firstpos == -1) firstpos = alphabet.Length + first;
        //        if (secondpos == -1) secondpos = alphabet.Length + second;
        //        return firstpos - secondpos;

        //    }
        //    return str1.Length - str2.Length;
        //}
        #endregion
        //public string[]  GetWords (string text)
        //{
        //    return Regex.Split(text, @"[^\p{L}`-]+")
        //        .Where(word => word.Length > 0)
        //        .ToArray();
        //}

        public (char, double)[] Task1(string text)
        {
            (char, double)[] answer = null;

            // code here
            //string alphabet = GetRussianAlphabet();
            //int[] counts = new int[alphabet.Length];
            //int total = 0;
            //int different = 0;

            //foreach (char letter in text.ToLower())
            //{
            //    if (char.IsLetter(letter))
            //    {
            //        total++;
            //    }
            //    int index = alphabet.IndexOf(letter);
            //    if (index >= 0)
            //    {
            //        if (counts[index] == 0)
            //        {
            //            different++;
            //        }
            //        counts[index]++;

            //    }
            //}

            //answer = new (char, double)[different];
            //int k = 0;
            //for (int i = 0; i < alphabet.Length; i++)
            //{
            //    if (counts[i] > 0)
            //    {
            //        double amount = (double)counts[i] / total;
            //        answer[k] = (alphabet[i], amount);
            //        k++;
            //    }
            //}
            return answer;
        }
        // end



        public char[] Task2(string text)
        {
            char[] answer = null;

            // code here

            // LINQ 


            //string prepared = text.ToLowerInvariant().Replace('\'', '`');


            //var firstletters = words
            //    .Select(word => word[0])
            //    .Where(letter => char.IsLetter(letter));

            //var groups = firstletters.GroupBy(letter => letter);

            //var sorted = groups
            //    .OrderByDescending(group => group.Count())
            //    .ThenBy(group => group.Key.ToString());

            //answer = sorted.Select(group => group.Key).ToArray();

            //// через foreach 

            //string prepared = "";
            //bool afterDigits = false;
            //foreach (char symbol in text.ToLowerInvariant())
            //{
            //    if (char.IsDigit(symbol))
            //    {
            //        prepared += ' ';
            //        afterDigits = true;
            //        continue;
            //    }
            //    if (afterDigits && char.IsLetter(symbol))
            //    {
            //        continue;
            //    }
            //    afterDigits = false;
            //    if (symbol == '\'') prepared += '`';
            //    else prepared += symbol;

            //}
            //string[] words = GetWords(prepared);

            //char[] letters = new char[words.Length];
            //int[] counts = new int[words.Length];
            //int different = 0;
            //foreach (string word in words)
            //{
            //    char letter = word[0];
            //    if (!char.IsLetter(letter))
            //    {
            //        continue;
            //    }
            //    int index = Array.IndexOf(letters, letter, 0, different);
            //    if (index == -1)
            //    {
            //        index = different;
            //        letters[index] = letter;
            //        different++;
            //    }
            //    counts[index]++;
            //}
            //Array.Resize(ref counts, different);
            //answer = new char[different];
            //int k = 0;
            //foreach (int _ in counts)
            //{
            //    int best = -1;
            //    int i = 0;
            //    foreach (int count in counts)
            //    {
            //        if (count > 0)
            //        {
            //            if (best == -1 || count > counts[best])
            //            {
            //                best = i;
            //            }
            //            else if (count == counts[best] &&
            //                string.Compare(
            //                    letters[i].ToString(),
            //                    letters[best].ToString(),
            //                    StringComparison.InvariantCulture) < 0)
            //            {
            //                best = i;
            //            }

            //        }
            //        i++;
            //    }
            //    answer[k] = letters[best];
            //    counts[best] = 0;
            //    k++;
            //}
            return answer;

        }

        // end



        public string[] Task3(string text, string sequence)
        {
            string[] answer = null;

            //// code here
            //string[] words = GetWords(text);
            //answer = new string[words.Length];
            //int count = 0;
            //foreach (string word in words)
            //{
            //    if (!word.Contains(sequence))
            //        continue;
            //    int index = Array.IndexOf(answer, word, 0, count);
            //    if (index >= 0) continue;
            //    answer[count] = word;
            //    ++count;
            //}
            //Array.Resize(ref answer, count);
            // end

            return answer;
        }
        public string[] Task4(string surnames)
        {
            string[] answer = null;

            // code here
            //answer = surnames.Split(',');
            //for (int i = 0; i < answer.Length; i++)
            //{
            //    answer[i] = answer[i].Trim();
            //}
            //for (int pass = 0; pass < answer.Length - 1; pass++)
            //{
            //    for (int j = 0; j < answer.Length - 1 - pass; j++)
            //    {
            //        if (CompareStrings(answer[j], answer[j + 1]) > 0)
            //        {
            //            string temp = answer[j];
            //            answer[j] = answer[j + 1];
            //            answer[j + 1] = temp;
            //        }
            //    }
            //}


            // end

            return answer;
        }
        public (int, double) Task5(char[][] symbols, out string[][] sentences)
        {
            (int, double) answer = (0, 0d);
            sentences = null;

            // code here


            // end

            return answer;
        }
    }
}