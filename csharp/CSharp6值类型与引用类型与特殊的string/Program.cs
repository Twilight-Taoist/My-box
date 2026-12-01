using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp6值类型与引用类型与特殊的string
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //值类型：存栈，拷贝数据，他变我不变。
            int a = 10;
            int b = a;
            b = 20;
            Console.WriteLine("a=={0},b=={1}",a,b);
            //引用类型，存堆，记录地址，他变我也变。（string 数组 类）
            int[] arr1=new int[] { 10 };
            int[] arr2 = arr1;
            Console.WriteLine("First:\narr[0]={0},arr2[0]={1}", arr1[0], arr2[0]);
            arr2[0] = 5;
            Console.WriteLine("Then:\narr[0]={0},arr2[0]={1}", arr1[0], arr2[0]);

            //new==新开房。
            arr2=new int[] { 99 };
            Console.WriteLine("After New:\narr[0]={0},arr2[0]={1}", arr1[0], arr2[0]);
            //string在C#中很特殊，改值自动new.
            string str1 = "123";
            string str2 = str1;
            Console.WriteLine("=========\nFirst:\nstr1=={0},str2=={1}", str1, str2);
            str2 = "321";
            Console.WriteLine("=========\nSecond:\nstr1=={0},str2=={1}", str1, str2);
        }
    }
}
