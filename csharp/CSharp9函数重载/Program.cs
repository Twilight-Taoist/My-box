using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp9函数重载
{

    internal class Program
    {
        static void Big(int a, int b)
        {
            Console.WriteLine("Max={0}", a > b ? a : b);

        }
        static void Big(float a, float b)
        {
            Console.WriteLine("Max={0}", a > b ? a : b);

        }
        static void Big(double a, double b)
        {
            Console.WriteLine("Max={0}", a > b ? a : b);

        }
        static void Main(string[] args)
        {
            Big(1, 2);
            Big(2.2f, 3.4f);
            Big(3.3, 4.3);
        }
    }
}
