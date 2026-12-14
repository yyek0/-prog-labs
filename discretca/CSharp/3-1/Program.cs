using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("???????? ????????:");
            Console.WriteLine("1 - ?????????? ??? ??????????");
            Console.WriteLine("2 - ?????????? ? ????????????");
            Console.WriteLine("3 - ????????? ??? ??????????");
            Console.WriteLine("4 - ????????? ? ????????????");
            Console.Write("??? ?????: ");
            int choice = int.Parse(Console.ReadLine());
            Console.Write("??????? n: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("??????? k: ");
            int k = int.Parse(Console.ReadLine()); 
            if (n < 0 || k < 0)
            {
                Console.WriteLine("n ? k ?? ????? ???? ??????????????");
                return;
            }
            if (choice == 1 || choice == 3)
            {
                if (k > n)
                {
                    Console.WriteLine("??? ????? ???????? k ?? ????? ???? ?????? n");
                    return;
                }
            }
            // ========== 1. ?????????? ??? ?????????? ==========
            if (choice == 1)
            {
                // A(n,k) = n! / (n-k)!
                long factorialN = 1;
                for (int i = 1; i <= n; i++)
                {
                    factorialN = factorialN * i;
                }
                long factorialNK = 1;
                for (int i = 1; i <= n - k; i++)
                {
                    factorialNK = factorialNK * i;
                }
                long result = factorialN / factorialNK;
                Console.WriteLine("?????????: " + result);
            }
            // ========== 2. ?????????? ? ???????????? ==========
            else if (choice == 2)
            {
                // A(n,k) = n^k
                long result = 1;
                for (int i = 1; i <= k; i++)
                {
                    result = result * n;
                }
                Console.WriteLine("?????????: " + result);
            }
            // ========== 3. ????????? ??? ?????????? ==========
            else if (choice == 3)
            {
                // C(n,k) = n! / (k! * (n-k)!)
                long factorialN = 1;
                for (int i = 1; i <= n; i++)
                {
                    factorialN = factorialN * i;
                }
                long factorialK = 1;
                for (int i = 1; i <= k; i++)
                {
                    factorialK = factorialK * i;
                }
                long factorialNK = 1;
                for (int i = 1; i <= n - k; i++)
                {
                    factorialNK = factorialNK * i;
                }
                long result = factorialN / (factorialK * factorialNK);
                Console.WriteLine("?????????: " + result);
            }
            // ========== 4. ????????? ? ???????????? ==========
            else if (choice == 4)
            {
                // C�(n,k) = (n+k-1)! / (k! * (n-1)!)
                long factorialNK1 = 1;
                for (int i = 1; i <= n + k - 1; i++)
                {
                    factorialNK1 = factorialNK1 * i;
                }
                long factorialK = 1;
                for (int i = 1; i <= k; i++)
                {
                    factorialK = factorialK * i;
                }
                long factorialN1 = 1;
                for (int i = 1; i <= n - 1; i++)
                {
                    factorialN1 = factorialN1 * i;
                }
                long result = factorialNK1 / (factorialK * factorialN1);
                Console.WriteLine("?????????: " + result);
            }
            else
            {
                Console.WriteLine("???????? ?????");
            }
        }
    }
}
