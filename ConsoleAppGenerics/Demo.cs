using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppGenerics
{
    internal class Demo<T>
    {
        public void Show(T num)
        {
            Console.WriteLine(num);
        }
    }
}
