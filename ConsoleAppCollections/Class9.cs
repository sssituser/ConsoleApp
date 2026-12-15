using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class9
    {
        static void Main (string[] args)
        {
            ArrayList al = new ArrayList ()
            {
                new Student(111,"abc",600),
                new Student(108,"def",510),
                new Student(106,"pqr",460),
                new Student(109,"lmn",500),
                new Student(107,"xyz",400),
                new Student(110,"stu",480),
            };
                      
            Console.WriteLine("---------------------------------------");
                      
            foreach(Student stu in al)
            {
                Console.WriteLine($"{stu.StudentId}\t{stu.StudentName}\t{stu.StudentMarks}");
            }
            al.Sort(new StudentIdComparer());            
            Console.WriteLine("---------------------------------------");
            foreach (Student stu in al)
            {
                Console.WriteLine($"{stu.StudentId}\t{stu.StudentName}\t{stu.StudentMarks}");
            }
        }
    }
}
