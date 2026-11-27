using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class HC:HB,IHD
    {
        public void Display ()
        {
            Console.WriteLine("Hi Iam Display method defined in HC class but came from IHD");
        }

        public void Show ()
        {
            Console.WriteLine("Hi Iam Show method from HC class");
        }
    }
}
