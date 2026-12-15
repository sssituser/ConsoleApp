using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class EmployeeIdComparer: IComparer
    {
       
            public int Compare (object x, object y)
            {
                Employee e1 = (Employee)x;
                Employee e2 = (Employee)y;

                return e1.EmpName.CompareTo(e2.EmpName);
            }

       
    }
}
