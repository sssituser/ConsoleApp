using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Class5
    {

        class A
        {
            public void Hi ()
            {
                Console.WriteLine("Hi");
            }
        }
       
        static void Main (string[] args)
        {
            A p = new A();
            p.Hi();
          
        }
    }
}
