using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Class2
    {
        static void Main (string[] args)
        {
            Console.Write("Enter int-1 : ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter int-2 : ");
            int num2 = int.Parse(Console.ReadLine());

            Console.Write("Enter float-1 : ");
            float f1 = float.Parse(Console.ReadLine());

            Console.Write("Enter flaot-2 : ");
            float f2 = float.Parse(Console.ReadLine());



            Console.Write("Enter str-1 : ");
            string s1 = Console.ReadLine();

            Console.Write("Enter str-2 : ");
            string s2 = Console.ReadLine();

            Console.WriteLine(num1+num2);
            Console.WriteLine(f1+f2);
            Console.WriteLine(s1+s2);








        }
    }
}
