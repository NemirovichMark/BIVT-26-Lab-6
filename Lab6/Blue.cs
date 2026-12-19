using System;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)


        #endregion
        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;

            string[] tmp = new string[text.Length];
            int cnt = 0;
            string w = "";
            bool hasNum = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (char.IsLetter(c) || c == '-' || c == '\'')
                {
                    w += c;
                }
                else if (char.IsDigit(c))
                {
                    hasNum = true;
                }
                else
                {
                    w = w.Trim('-', '\'');
                    if (w.Length > 0 && !hasNum) tmp[cnt++] = w;
                    w = "";
                    hasNum = false;
                }
            }

            w = w.Trim('-', '\'');
            if (w.Length > 0 && !hasNum) tmp[cnt++] = w;

            if (cnt == 0) return null;

            string[] res = new string[cnt];
            for (int i = 0; i < cnt; i++) res[i] = tmp[i];
            return res;
        }

        public string[] GetNumbers(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;

            string[] tmp = new string[text.Length];
            int cnt = 0;
            int i = 0;

            while (i < text.Length)
            {
                bool neg = text[i] == '-' && i + 1 < text.Length && char.IsDigit(text[i + 1]);

                if (char.IsDigit(text[i]) || neg)
                {
                    int st = i;
                    if (neg) i++;

                    while (i < text.Length && (char.IsDigit(text[i]) || text[i] == '.' || text[i] == ','))
                    {
                        if ((text[i] == '.' || text[i] == ',') && (i + 1 >= text.Length || !char.IsDigit(text[i + 1])))
                            break;
                        i++;
                    }

                    bool isWord = (st > 0 && char.IsLetter(text[st - 1])) ||
                                  (i < text.Length && char.IsLetter(text[i])) ||
                                  (i + 1 < text.Length && text[i] == '-' && char.IsLetter(text[i + 1]));

                    if (!isWord) tmp[cnt++] = text.Substring(st, i - st);
                }
                else i++;
            }

            if (cnt == 0) return null;

            string[] res = new string[cnt];
            for (int j = 0; j < cnt; j++) res[j] = tmp[j];
            return res;
        }

        public int Parse(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;

            int res = 0, sign = 1, st = 0;
            if (text[0] == '-')
            {
                sign = -1;
                st = 1;
            }

            for (int i = st; i < text.Length; i++)
            {
                if (text[i] == '.' || text[i] == ',') break;
                if (char.IsDigit(text[i])) res = res * 10 + (text[i] - '0');
            }

            return res * sign;
        }






        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            if (string.IsNullOrEmpty(text) || lineSize <= 0)
                return null;
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                return null;


            string[] arr = new string[words.Length];
            int len = 0;
            string str = "";
            for (int i = 0; i < words.Length; i++)
            {
                if (str == "")
                    str = words[i];
                else if (str.Length + words[i].Length + 1 <= lineSize)
                    str += " " + words[i];
                else
                {
                    arr[len++] = str;
                    str = words[i];
                }
            }
            if (str != "")
                arr[len++] = str;
            answer = new string[len];
            for (int i = 0; i < len; i++)
                answer[i] = arr[i];

            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;

            // code here
            if (string.IsNullOrEmpty(text)) return null;
            if (string.IsNullOrEmpty(sequence)) return text;

            string[] words = GetWords(text);
            answer = text;
            if (words == null) return answer.Trim();


            for (int i = 0; i < words.Length; i++)
            {
                if (!words[i].Contains(sequence)) continue;

                int pos = answer.IndexOf(words[i]);
                while (pos != -1)
                {
                    bool leftOk = pos == 0 || (!char.IsLetter(answer[pos - 1]) && answer[pos - 1] != '-' && answer[pos - 1] != '\'');
                    int end = pos + words[i].Length;
                    bool rightOk = end == answer.Length || (!char.IsLetter(answer[end]) && answer[end] != '-' && answer[end] != '\'');

                    if (leftOk && rightOk)
                    {
                        while (pos > 0 && char.IsPunctuation(answer[pos - 1]) && answer[pos - 1] != '.' && answer[pos - 1] != '!' && answer[pos - 1] != '?' && answer[pos - 1] != '-')
                            pos--;

                        while (end < answer.Length && char.IsPunctuation(answer[end]) && answer[end] != '.' && answer[end] != '!' && answer[end] != '?' && answer[end] != '-')
                            end++;

                        if (end < answer.Length && (answer[end] == '.' || answer[end] == '!' || answer[end] == '?'))
                        {
                        }
                        else if (pos > 0 && answer[pos - 1] == ' ')
                        {
                            pos--;
                        }
                        else if (end < answer.Length && answer[end] == ' ')
                        {
                            end++;
                        }

                        answer = answer.Remove(pos, end - pos);
                        break;
                    }
                    pos = answer.IndexOf(words[i], pos + 1);
                }
            }

            answer = answer.Trim();

            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;

            // code here
            string[] words = GetWords(text);
            if (words == null || words.Length == 0) return null;

            char[] arr = new char[words.Length];
            for (int i = 0; i < words.Length; i++) arr[i] = char.ToLower(words[i][0]);

            Array.Sort(arr);

            (char, double)[] tmp = new (char, double)[arr.Length];
            int u = 0, cnt = 1;

            for (int i = 1; i <= arr.Length; i++)
            {
                if (i < arr.Length && arr[i] == arr[i - 1]) cnt++;
                else
                {
                    tmp[u++] = (arr[i - 1], (double)cnt / arr.Length);
                    cnt = 1;
                }
            }

            answer = new (char, double)[u];
            for (int i = 0; i < u; i++) answer[i] = tmp[i];


            for (int i = 0; i < answer.Length - 1; i++)
            {
                for (int j = 0; j < answer.Length - 1 - i; j++)
                {
                    if (answer[j].Item2 < answer[j + 1].Item2 ||
                       (answer[j].Item2 == answer[j + 1].Item2 && answer[j].Item1 > answer[j + 1].Item1))
                    {
                        var t = answer[j];
                        answer[j] = answer[j + 1];
                        answer[j + 1] = t;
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
            string[] nums = GetNumbers(text);
            if (nums == null) return 0;
            for (int i = 0; i < nums.Length; i++) answer += Parse(nums[i]);

            // end

            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here
            if (symbols == null || symbols.Length == 0) return 0;

            words = new string[symbols.Length][];
            int[] sc = new int[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                if (symbols[i] == null || symbols[i].Length == 0)
                {
                    words[i] = new string[0];
                    continue;
                }

                string[] tmp = new string[symbols[i].Length];
                int cnt = 0;
                string w = "";

                for (int j = 0; j < symbols[i].Length; j++)
                {
                    if (char.IsLetter(symbols[i][j])) w += symbols[i][j];
                    else if (w.Length > 0)
                    {
                        tmp[cnt++] = w;
                        w = "";
                    }
                }

                if (w.Length > 0) tmp[cnt++] = w;

                words[i] = new string[cnt];
                for (int j = 0; j < cnt; j++) words[i][j] = tmp[j];
                sc[i] = cnt;
            }

            Array.Sort(sc);

            int max = sc[sc.Length - 1];
            int n = sc.Length;
            double med = n % 2 == 1 ? sc[n / 2] : (sc[n / 2 - 1] + sc[n / 2]) / 2.0;

            answer = max - med;

            // end

            return answer;
        }
    }
}