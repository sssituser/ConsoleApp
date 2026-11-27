using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Employee
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public int EmployeeSalary { get; set; }

        public Employee (int EmployeeId, string EmployeeName, int EmployeeSalary)
        {
            this.EmployeeId = EmployeeId;
            this.EmployeeName = EmployeeName;
            this.EmployeeSalary = EmployeeSalary;
        }     
        public override string ToString ()
        {
            return $"Employee ID : {EmployeeId}\nEmployee Name : {EmployeeName}\nEmployeeSalary : {EmployeeSalary}";
        }
        public override bool Equals (object obj)
        {
           Employee res = obj as Employee;     
            return this.EmployeeId==res.EmployeeId && this.EmployeeName==res.EmployeeName 
                && this.EmployeeSalary==res.EmployeeSalary;

        }
    }
}
