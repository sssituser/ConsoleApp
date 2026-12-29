using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mutitasking
{
  partial  class Demo
    {
        public void Sum ()
        {
            Console.WriteLine("Hi Iam Sum Method from class Demo");
        }
        public void Sub ()
        {
            Console.WriteLine("Hi Iam Sub Method from class Demo");
        }
    }
    internal class Class7
    {
        static void Main (string[] args)
        {
            Demo demo = new Demo();
            demo.Sum();
            demo.Sub();
            demo.Mul();
            demo.Div();
        }
    }
}
