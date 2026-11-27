using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Test
    {
        public void Show (bool x)
        {
            Console.WriteLine($"x = {x}");
        }
        public void Show (int x)
        {
            Console.WriteLine($"x = {x}");
        }
        public void Show (double x)
        {
            Console.WriteLine($"x = {x}");
        }
        public void Show (string x)
        {
            Console.WriteLine($"x = {x}");
        }
        public static void Display (int val)
        {
            Console.WriteLine($"value : {val}");
        }
        public static void Display (bool val)
        {
            Console.WriteLine($"value : {val}");
        }
        public static void Display (string val)
        {
            Console.WriteLine($"value : {val}");
        }
        public static void Display (double val)
        {
            Console.WriteLine($"value : {val}");
        }
    }
}
