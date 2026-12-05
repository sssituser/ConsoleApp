using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppGenerics
{
    internal class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int StudentMarks { get; set; }

        public override string ToString ()
        {
            return $"Student Info : {StudentId}\t{StudentName}\t{StudentMarks}";
        }
    }
}
