using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("???????? ???????:");
            Console.WriteLine("1 - ????? n-? ????? ?????????");
            Console.WriteLine("2 - ????? ????? ?????? n ????? ?????????");
            Console.Write("??? ?????: ");
            int variant = int.Parse(Console.ReadLine());
            Console.Write("??????? n: ");
            int n = int.Parse(Console.ReadLine());
            if (variant == 1)
            {
                // ????? n-?? ????? ?????????
                if (n == 1 || n == 2)
                {
                    Console.WriteLine("?????????: 1");
                }
                else
                {
                    int a = 1;
                    int b = 1;
                    int c = 0;

                    for (int i = 3; i <= n; i++)
                    {
                        c = a + b;
                        a = b;
                        b = c;
                    }
                    Console.WriteLine("?????????: " + c);
                }
            }
            else if (variant == 2)
            {
                // ????? ?????? n ????? ?????????
                if (n == 1)
                {
                    Console.WriteLine("?????????: 1");
                }
                else if (n == 2)
                {
                    Console.WriteLine("?????????: 2");
                }
                else
                {
                    int a = 1;
                    int b = 1;
                    int sum = 2;   // 1 + 1
                    for (int i = 3; i <= n; i++)
                    {
                        int c = a + b;
                        sum = sum + c;
                        a = b;
                        b = c;
                    }
                    Console.WriteLine("?????????: " + sum);
                }
            }
            else
            {
                Console.WriteLine("???????? ???????");
            }
        }
    }
}
