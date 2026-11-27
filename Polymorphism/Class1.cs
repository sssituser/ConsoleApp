using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Class1
    {
        static void Main (string[] args)
        {
            Console.WriteLine(10);
            Console.WriteLine(10.5);
            Console.WriteLine("abc");
            Console.WriteLine(true);
           
            Mover mv=new Mover();
            mv.Area(5);
            mv.Area(5, 6);
            mv.Area(6.7);
        }
    }
}
