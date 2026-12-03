using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp8变长参数与可选参数
{
    internal class Program
    {
        static void SumAndAverage(params int[] a)
        {
            int sum = 0;
            int n = 0;
            for (int i=0 ; i<a.Length;i++,n++)
            {
                sum+= a[i];
             
            }
            Console.WriteLine("Sum={0};Average={1}",sum,sum/n);

        }

        static void Zhj(string str1,string str2="12345",string str3 = "54321")
        {
            Console.WriteLine("str1={0};str2={1};str3={2}",str1,str2,str3);

        }
        static void Main(string[] args)
        {
            //变长参数param,只能有一个，必须在最后，只能跟数组
            SumAndAverage(1, 2, 3, 4, 5, 6, 7, 8, 9);
            //可选参数可以有多个，但需要放在所有正常参数之后；
            Zhj("111");
            Zhj("222", "789");
            Zhj("333", "789", "0000");
        }
    }

}
