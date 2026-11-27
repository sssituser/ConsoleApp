using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Class6
    {
        static void Main (string[] args)
        {
            Employee emp1 = new Employee(111,"abc",50000);
            Employee emp2 = new Employee(111,"abc",50000);
            Employee emp3 = new Employee(112,"abc",50000);
           
            Console.WriteLine(emp1);// calls ToString() method from object class overrided in Emp
            Console.WriteLine(emp1.Equals(emp2));
            Console.WriteLine(emp2.Equals(emp3));
        }
    }
}
