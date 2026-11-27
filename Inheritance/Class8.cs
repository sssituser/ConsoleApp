using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Class8
    {
        static void Main (string[] args)
        {
            Child1 c1 = new Child1();
            c1.Sum();
            c1.Sub();

            Child2 c2 = new Child2();
            c2.Mul();
            c2.Div();

            Child3 c3 = new Child3();
            c3.Rem();
        }
    }
}
