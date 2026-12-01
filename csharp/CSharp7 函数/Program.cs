using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp7_函数
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int max=Tool.Max(5, 7);
            Console.WriteLine(max);
            bool run = Tool.ShiRunNian(2008);
            Console.WriteLine(run);
        }

    }
    class Tool
    {
        public static int Max (int a,int b)
        {
           return a > b ? a : b;     
        }

        public static bool ShiRunNian(int a) 
        {
            bool b = false;
            if (a%400==0||(a%4==0 && a % 100 != 0))
            {
                b= true;
            }
            return b;
        }
    }
}
