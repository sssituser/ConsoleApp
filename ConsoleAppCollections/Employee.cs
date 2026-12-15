using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Employee : IComparable<Employee>
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int EmpSal { get; set; }
        public Employee (int EmpId, string EmpName, int EmpSal)
        {
            this.EmpId = EmpId;
            this.EmpName = EmpName;
            this.EmpSal = EmpSal;
        }
        public override string ToString ()
        {
            return $"{EmpId}\t{EmpName}\t{EmpSal}";
        }

        public int CompareTo (Employee other)
        {
            // ID Compmare
            //if (this.EmpId < other.EmpId)
            //{
            //    return -1 ;
            //}
            //if (this.EmpId > other.EmpId)
            //{
            //    return 1;
            //}
            //return 0 ;

            // Namewise compare
            //return this.EmpName.CompareTo(other.EmpName);

            if (this.EmpSal < other.EmpSal)
            {
                return 1;
            }
            if (this.EmpSal > other.EmpSal)
            {
                return -1;
            }
            return 0;
        }
    }
}
