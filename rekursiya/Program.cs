using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rekursiya
{
    class Program
    {
        static int Factorial(int num)
        {
            if (num == 0)
            {
                return 1;
            }

            return num * Factorial(num - 1);
        }
        static int Fibonachi(int n)
        {
            if (n == 0)
            {
                return 0;
            }
            if (n == 1)
            {
                return 1;
            }

            return Fibonachi(n - 1) + Fibonachi(n - 2);
        }
        static int sumnum(int n)
        {
            if (n < 10)
            {
                return n;
            }

            return (n % 10) + (sumnum(n / 10));
        }
        static bool Polindrom(string p)
        {
            if (p == null || p.Length == 1)
            {
                 return true;
            }

            if (char.ToLower(p[0]) != char.ToLower(p[p.Length - 1]))
            {
                return false;
            }

            return Polindrom(p.Substring(1, p.Length - 2));
        }
        static void Main(string[] args)
        {
            Console.WriteLine(Factorial(5));
            Console.WriteLine(Factorial(0));
            int n = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write(Fibonachi(i) + " ");
            }
            Console.WriteLine();
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(sumnum(a));
            Console.WriteLine();
            string p = Console.ReadLine();
            if (Polindrom(p))
            {
                Console.WriteLine($"Слово полиндром");
            }
            else
            {
                Console.WriteLine($"Слово не полиндром");
            }
        }
    }
}
