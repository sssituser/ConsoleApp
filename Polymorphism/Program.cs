using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Program
    {
        static void Main (string[] args)
        {
            Test t = new Test();
            t.Show(10);
            t.Show(10.5);
            t.Show("abc");
            t.Show(true);
            Console.WriteLine("abc","pqr","def");
            Test.Display(10);
            Test.Display(10.5);
            Test.Display("abc");
            Test.Display(true);


        }
    }
}
