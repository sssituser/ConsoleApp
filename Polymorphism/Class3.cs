using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Class3
    {
        static void Main (string[] args)
        {
            Console.WriteLine("==================Object-1=============");
            Demo d1 = new Demo();
            d1.ReadNums();
            d1.GetNums();

            Console.WriteLine("==================Object-2=============");
            Demo d2 = new Demo();
            d2.ReadNums();
            d2.GetNums();


            Console.WriteLine("==================Object-3=============");
            Demo d3 = new Demo();
            d3 = d1 + d2;
            d3.GetNums();
        }
    }
}
