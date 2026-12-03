using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp10结构体
{
    //结构体：用于存放一类值或函数表示特定集合的数据集合体
    public struct Student
    {
        public int age;
        public string sex;
        public string name;
         public int Id;
        public void Show()
        {
            Console.WriteLine("我的年龄是 {0} ，性别是 {1} ，姓名是 {2} ，学号是 {3}",age,sex,name,Id);
        }
        // 构造函数，必须与结构体同名，必须赋值。
        public Student(int age,string sex,string name ,int Id)
        {
            this .age = age;
            this.sex = sex;
            this.name = name;
            this.Id = Id;
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1=new Student();
            s1.age = 18;
            s1.sex = "Man";
            s1.name = "xxs";
            s1.Id = 10000;
            s1.Show();

            Student s2 = new Student(18,"Wuman","HHH",909090);
            s2.Show();
        }
    }
}
