using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppConstructorInheritance
{

    // sealed class is class which cant be inherited.
    internal  class Deparatment :Address
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public string DeptLoc{ get; set; }
        public Deparatment (int DeptId, string DeptName, string DeptLoc, string hno, string area, string pin):base( hno,  area,  pin)
        {
            this.DeptId= DeptId;
            this.DeptName= DeptName;
            this.DeptLoc= DeptLoc;
        }
        public void GetDept ()
        {
            Console.WriteLine($"Dept ID   : {DeptId}");
            Console.WriteLine($"Dept Name : {DeptName}");
            Console.WriteLine($"Dept Location : {DeptLoc}");
        }
    }
}
