using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Child2 : BaseClass
    {
        public void Mul ()
        {
            Console.WriteLine($"Mul is :{num1*num2}");
        }
        public void Div ()
        {
            Console.WriteLine($"Quo is : {num1/num2}");
        }
    }
}
