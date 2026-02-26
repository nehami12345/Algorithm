using System.Collections;

namespace ConsoleApp1
{
    internal class Program
    {
        //1
        public static int sumSet(int[] arr, int sum, int ind)
        {
            if (ind < 0)
            {
                return sum;
            }
            return Math.Max(sumSet(arr, sum + arr[ind], ind - 1), sumSet(arr, 0, ind - 1));
        }
        public static int ex1(int[] arr)
        {
            int sum = sumSet(arr, 0, arr.Length - 1);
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

        //2
        //It is exsitinig in another class

        //3
        public List<int> ex3(LinkedList<int> head)
        {
            LinkedListNode<int> temp1 = head.First;
            LinkedListNode<int> temp2 = head.First;

            int[,] mat = new int[head.Count, head.Count];
            int i = 0;
            int j = 0;

            while (temp1 != null)
            {
                j = 0;
                temp2 = head.First;

                while (temp2 != null)
                {
                    if (i > 0 && mat[i - 1, j] < temp2.Value)
                    {
                        mat[i, j] = temp2.Value;
                    }
                    else if (i == 0)
                    {
                        mat[i, j] = temp2.Value;
                    }

                    j++;
                    temp2 = temp2.Next;
                }

                i++;
                temp1 = temp1.Next;
            }
            List<int> h = new List<int>();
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

                        for (int r = 0; r < mat.GetLength(1); r++)
                        {
                            h.Add(mat[k, r]);
                        }
                    }
                }

            }
            return h;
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
            return Math.Max(n - s, n - t) + 1;
        }
        static void Main(string[] args)
        {

        }
    }

}
