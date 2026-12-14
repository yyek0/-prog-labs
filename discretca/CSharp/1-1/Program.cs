namespace _111
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] A = { "r", "b", "c", "d", "ufa", "f", "1" };
            string[] B = { "d", "e", "f", "g", "h", "i", "birsk" };
            Console.WriteLine("????????? A:");
            PrintArray(A);
            Console.WriteLine("????????? B:");
            PrintArray(B);
            Console.WriteLine("1. ??????????? A ? B:");
            PrintArray(Union(A, B));
            Console.WriteLine("2. ??????????? A ? B:");
            PrintArray(Intersection(A, B));
            Console.WriteLine("3. ????????? ????? A ? B:");
            PrintArray(Symmetric(A, B));
            Console.WriteLine("4. ???????? A ? B:");
            PrintArray(Difference(A, B));
            Console.WriteLine("5. ???????? B ? A:");
            PrintArray(Difference(B, A));
        }
        static void PrintArray(string[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]);
                if (i < arr.Length - 1) Console.Write(" ");
            }
            Console.WriteLine();
        }
        static bool Contains(string[] arr, string value)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == value)
                    return true;
            }
            return false;
        }
        static string[] Union(string[] A, string[] B)
        {
            string[] temp = new string[A.Length + B.Length];
            int count = 0;

            for (int i = 0; i < A.Length; i++)
            {
                temp[count++] = A[i];
            }
            for (int i = 0; i < B.Length; i++)
            {
                if (!Contains(A, B[i]))
                {
                    temp[count++] = B[i];
                }
            }
            string[] result = new string[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = temp[i];
            }
            return result;
        }
        static string[] Intersection(string[] A, string[] B)
        {
            string[] temp = new string[Math.Min(A.Length, B.Length)];
            int count = 0;

            for (int i = 0; i < A.Length; i++)
            {
                if (Contains(B, A[i]))
                {
                    temp[count++] = A[i];
                }
            }
            string[] result = new string[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = temp[i];
            }
            return result;
        }
        static string[] Symmetric(string[] A, string[] B)
        {
            string[] diffAB = Difference(A, B);
            string[] diffBA = Difference(B, A);
            return Union(diffAB, diffBA);
        }
        static string[] Difference(string[] A, string[] B)
        {
            string[] temp = new string[A.Length];
            int count = 0;

            for (int i = 0; i < A.Length; i++)
            {
                if (!Contains(B, A[i]))
                {
                    temp[count++] = A[i];
                }
            }
            string[] result = new string[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = temp[i];
            }
            return result;
        }
    }
}
