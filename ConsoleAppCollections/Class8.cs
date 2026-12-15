using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
   
    internal class Class8
    {
        static void Main (string[] args)
        {
            ArrayList al = new ArrayList();
            Employee[] emps = {
            new Employee(113,"pqr",50000), 
            new Employee(110,"abc",55000), 
            new Employee(114,"def",45000), 
            new Employee(111,"lmn",70000), 
            new Employee(112,"xyz",75000), 
            new Employee(115,"ghi",80000), 
                
            };
            al.AddRange(emps);
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("EmpId\tEmpName\tEmpSal");
            Console.WriteLine("-------------------------------------------");
            foreach(Employee emp in al)
            {
                Console.WriteLine(emp);
            }
           
            al.Sort(new EmployeeIdComparer());
            Console.WriteLine("Displaying the ArrayList after Sorting");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("EmpId\tEmpName\tEmpSal");
            Console.WriteLine("-------------------------------------------");
            foreach (Employee emp in al)
            {
                Console.WriteLine(emp);
            }



        }
    }
}
