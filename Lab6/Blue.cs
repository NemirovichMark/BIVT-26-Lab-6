using System;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)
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

        #endregion
        
        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;
            // длина каждой строки не больше lineSize символов
            // слова нельзя разрывать 
            // на конце строк не должно быть пробелов 

            // code here
            if (text == null || text == "" || lineSize <= 0)
                return null;

            string[] a = text.Split(' ').Where(w => w != "").ToArray();// избавляемся от пустых кусков после разрезания

            if (a.Length == 0) // в тексте только пробелы 
                return null;

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i].Length > lineSize)
                    return null;
            }

            string[] t = new string[a.Length]; // временный массив 
            string s = a[0]; // самое первое слово 
            int k = 0; // счетчик 

            for (int i = 1; i < a.Length; i++)
            {
                if (s.Length + 1 + a[i].Length <= lineSize)
                {
                    s += " " + a[i]; // входит => добавляем пробел и новое слово к строке s
                }
                else
                {
                    t[k] = s;
                    k++;
                    s = a[i]; //собираем новую строку 
                }
            }

            t[k] = s;
            k++;

            answer = new string[k]; //итоговый массив
            for (int i = 0; i < k; i++)
            {
                answer[i] = t[i];
            }
            // end


            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;
            
            // code here
           
            if (text == null || sequence == null)
                return null;

            if (sequence == "")
                return text;

            string[] a = text.Split(' ').Where(w => w != "").ToArray();
            char[] end = { '.', '!', '?' };

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i].Contains(sequence))
                    
                {
                    string e = "";
                    for (int j = 0; j < a[i].Length; j++)
                    {
                        if (end.Contains(a[i][j]))
                            e += a[i][j];
                    }
                    a[i] = e;
                }
            }

            string[] t = a.Where(w => w != "").ToArray();
            answer = "";
            for (int i = 0; i < t.Length; i++)
            {
                if (i > 0)
                    answer += " ";
                answer += t[i];
            }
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