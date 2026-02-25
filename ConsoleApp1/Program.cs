using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Algorithm
{
    internal class Program
    {
        //1
        public static int ex1(int[] arr, int sum, int i)
        {
            if (i == arr.Length)
            {
                return sum;
            }
            return Math.Max(ex1(arr, sum + arr[i], i + 1), ex1(arr, 0, i + 1));
        }
        public static int ex11(int[] arr)
        {
            int sum = ex1(arr, 0, 0);
            int tempSum, s = 0, e = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                tempSum = 0;
                for (int j = i; j < arr.Length; j++)
                {
                    tempSum += arr[j];
                    if (tempSum == sum)
                    {
                        s = i;
                        e = j;
                    }
                }
            }
            return s;
        }

        //3
        public int ex3(LinkedList<int> head)
        {
            LinkedList<int> temp1 = head;
            LinkedList<int> temp2 = head;

            int[,] mat = new int[temp1.Count, temp2.Count];
            int i = 0;
            int j = 0;
            while (temp1 != null)
            {
                while (temp2 != null)
                {

                    if (mat[i - 1, j] < temp2.value)
                    {
                        mat[i, j++] = temp2.value;
                    }
                    temp2 = temp2.next;
                }
                temp1 = temp1.next;
            }

            //חלוץ הפתרון
            for (int t = mat.GetLength(1); t > 0; j--)
            {
                for (int k = 0; k < mat.GetLength(1);)
                {
                    if (mat[k, t] != 0)
                    {
                        i++;
                    }
                    if (mat[k, t] != 0)
                    {
                        List<int> h = new List<int>();
                        for (int r = 0; r < mat.GetLength(1); r++)
                        {
                            h.Add(mat[k, r]);
                        }
                    }
                }

            }
        }

        //4
        public int ex4(int[] arr, int sum, int x, int n)
        {
            if (n < 0)
            {
                return 0;
            }
            if (sum == x)
            {
                return 1 + ex4(arr, sum, x, n - 1);
            }
            if (sum + arr[n] <= x)
            {
                return ex4(arr, sum + arr[n], x, n - 1)
                    + ex4(arr, sum, x, n - 1);
            }
            return ex4(arr, sum, x, n - 1);
        }

        //5
        public int ex5(int n, int t, int s)
        {
            Math.Max(n - s, n - t) + 1;
            return Math.Max(t, s) + 1;
        }
        static void Main(string[] args)
        {

        }
    }

}
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Algorithm
//{
//    2
//    internal class ex2
//    {
//        public Hashtable hashtable = new();
//        int temp = 0;
//        DateTime aalTime;

//        public void Set(int key, int value)
//        {
//            this.hashtable.Add(key, value);
//        }
//        public int Get(int key)
//        {
//            if (this.hashtable.ContainsKey(key) && this.aalTime < this.hashtable.ContainsKey(key).time)
//                return hashtable.getValue(key);
//            if (!this.hashtable.ContainsKey(key))
//                return int.MinValue;
//            return temp;
//        }
//        public void SetAll(int val)
//        {
//            temp = val;
//            aalTime = DateTime.Now;
//        }

//    }
//}