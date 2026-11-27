using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppConstructorInheritance
{
    internal class Employee :Deparatment
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }

        public int EmployeeSalary { get; set; }

        public Employee (int EmployeeId, string EmployeeName, int EmployeeSalar, 
            int DeptId, string DeptName, string DeptLoc, string hno, string area, string pin) 
            :base( DeptId,  DeptName,  DeptLoc, hno, area, pin)
        {
            this.EmployeeId = EmployeeId;
            this.EmployeeName = EmployeeName;
            this.EmployeeSalary= EmployeeSalary;
        }
        public void GetEmployee ()
        {
            Console.WriteLine($"Employee ID    : {EmployeeId}");
            Console.WriteLine($"Employee Name  : {EmployeeName}");
            Console.WriteLine($"Employee Salary: {EmployeeSalary}");
        }
    }
}
