using System;
using System.Collections;

namespace ConsoleAppCollections
{
    internal class StudentIdComparer : IComparer
    {
        public int Compare (object x, object y)
        {
           Student s1 = (Student)x;
           Student s2 = (Student)y;
            // code for sorting ID wise
            //if (s1.StudentId < s2.StudentId)
            //{
            //    return -1;
            //}
            //if (s1.StudentId > s2.StudentId)
            //{
            //    return 1;
            //}
            //return 0;
            //Code for Namewise

            //return s1.StudentName.CompareTo (s2.StudentName);


            //code for sorting Marks wise
            if (s1.StudentMarks < s2.StudentMarks)
            {
                return -1;
            }
            if (s1.StudentMarks > s2.StudentMarks)
            {
                return 1;
            }
            return 0;


        }
    }
}
