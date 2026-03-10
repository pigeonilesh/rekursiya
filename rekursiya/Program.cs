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
        static void Polindrom(string p, int a, int b)
        {
            bool t = true;
            if (p[a] != p[b])
            {
                t = false;
            }

            if (p[a] == p[b])
            {
                Polindrom(p, a + 1, b - 1);
                t = true;
            }
            
            if (t)
            {
                Console.WriteLine($"Слово полиндром");
            }
            else
            {
                Console.WriteLine($"Слово неполиндром");
            }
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
            Polindrom(p, 0, p.Length - 1);
        }
    }
}
