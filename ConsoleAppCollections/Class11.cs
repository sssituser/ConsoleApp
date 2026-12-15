using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class11
    {
        static void Main (string[] args)
        {
            List<Employee> emplist = new List<Employee> ()
            {
                new Employee(115,"stu",60000),
                new Employee(114,"abc",65000),
                new Employee(112,"pqr",68000),
                new Employee(113,"lmn",70000),
                new Employee(111,"xyz",75000),
            };

            Console.WriteLine("==============Employee List==========");
            foreach (Employee emp in emplist) 
            {
                Console.WriteLine(emp);
            }

            emplist.Sort();

            Console.WriteLine("==============Employee List==========");
            foreach (Employee emp in emplist)
            {
                Console.WriteLine(emp);
            }


        }
    }
}
