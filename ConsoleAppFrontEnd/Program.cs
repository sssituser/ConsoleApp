using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
namespace ConsoleAppFrontEnd
{
    internal class Program
    {
        static void Main (string[] args)
        {
            Console.Write("Enter Employee ID : ");
            int eid = int.Parse(Console.ReadLine());

            Console.Write("Enter Employee Name : ");
            string ename = Console.ReadLine();

            Console.Write("Enter Employee Salary : ");
            int esal =int.Parse(Console.ReadLine());

            

        }
    }
}
