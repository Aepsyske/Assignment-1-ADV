using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    internal class Program
    {
        public static void ArrayReverse(ArrayList a)
        {
            int left = 0;
            int right = a.Count - 1;

            while(left < right)
            {
                object temp = a[left];
                a[left] = a[right];
                a[right] = temp;

                left++;
                right--;
            }
        }

        public static List<int> Even(List<int> a)
        {
            List<int> EvenNos = new List<int>();
            foreach(int i in a)
            {
                if(i % 2 == 0) { EvenNos.Add(i); }
            }
            return EvenNos;
        }

        public static int RChar(string str)
        {
            Dictionary<char, int> countMap = new Dictionary<char, int>();

            foreach (char c in str)
            {
                if (countMap.ContainsKey(c))
                    countMap[c]++;
                else
                    countMap[c] = 1;
            }

            for (int i = 0; i < str.Length; i++)
            {
                if (countMap[str[i]] == 1)
                    return i;
            }
            return -1;
        }
        static void Main(string[] args)
        {
            //Assignment 1 ADV
            #region Q1
            //Range<int> r = new Range<int>(10, 50);
            //Console.WriteLine(r.IsInRange(20));
            //Console.WriteLine("Length : " + r.Length());
            #endregion

            #region Q2
            //ArrayList a = new ArrayList() { 1, 2, 3, 4, 5, };
            //ArrayReverse(a);
            //Console.WriteLine("[" + string.Join(",", a.ToArray()) + "]");
            #endregion

            #region Q3
            //List<int> a = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //List<int> b = Even(a);
            //Console.WriteLine("[" + string.Join(",", b.ToArray()) + "]");
            #endregion

            #region Q4
            //FixedSizeList<string> list = new FixedSizeList<string>(2);
            //list.Add("Abdelaziz");
            //list.Add("Tarek");
            //Console.WriteLine(list.Get(1));
            #endregion

            #region Q5
            //string text = "AAbdelaziz";
            //int i = RChar(text);
            //Console.WriteLine(i);
            #endregion
        }
    }
}
