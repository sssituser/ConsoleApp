using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppConstructorInheritance
{
    internal class Class1
    {
        static void Main (string[] args)
        {
            Employee emp1 = new Employee(111,"kiran",5000,11,"Developer","Hyd","11-22-44","Hi-Tech city","500085");
            emp1.GetEmployee();
            emp1.GetDept();
            emp1.GetAddress();
        }
    }
}
