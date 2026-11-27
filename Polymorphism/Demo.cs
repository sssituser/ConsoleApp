using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Demo
    {
        int num1, num2;
        public void ReadNums ()
        {
            Console.Write("Enter num1 : ");
            num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter num2 : ");
            num2 = int.Parse(Console.ReadLine());
        }

        public void GetNums ()
        {
            Console.WriteLine($"num1 : {num1}\tnum2 : {num2}");
        }
        public static Demo operator+(Demo obj1, Demo obj2)
        {
            Demo res = new Demo();
            res.num1 = obj1.num1+obj2.num1;
            res.num2 = obj1.num2+obj2.num2;
            return res;
        }
    }
}
