using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp5继承的尝试
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var a = new First();
            a.one(10);
            var b = new Second();
            b.one(20);
            b.two();
        }
        
    }
    class First
    {
        private int HP=100;
        public void one(int x)
        {
            HP -= x;
            Console.WriteLine("HP={0}",HP);
        }
    }
    class Second : First 
    {
        public void two ()
        {
            Console.WriteLine("OK");
        }
    }
}
