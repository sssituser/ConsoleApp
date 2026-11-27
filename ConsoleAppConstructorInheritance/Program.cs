using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppConstructorInheritance
{
    internal class Program
    {
        static void Main (string[] args)
        {
            Student s1 = new Student(111,"abc",500,"1-2-3","KPHB","500085");
            s1.GetStudent();
           
        }
    }
}
