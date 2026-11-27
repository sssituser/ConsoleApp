using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppConstructorInheritance
{
    internal class Student:Address
    {
        int studentId;
        string studentName;
        int studentMarks;
        public Student (int id, string name, int marks, string hno, string area, string pin):base(hno, area, pin)
        {
            studentId = id;
            studentName = name;
            studentMarks = marks;
            
        }
        public void GetStudent ()
        {
            Console.WriteLine($"Student Id : {studentId}\nStudent Name : {studentName}\nStudent Marks : {studentMarks}");
            GetAddress();
        }
    }
}
