using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Child1 : BaseClass
    {
        public void Sum ()
        {
            Console.WriteLine($"Sum is : {num1+num2}");
        }
        public void Sub ()
        {
            Console.WriteLine($"Sub is : {num1 - num2}");
        }
    }
}
