using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class17
    {
        static void Main (string[] args)
        {
            SortedDictionary<int, string> students = new SortedDictionary<int, string>()
            {
                { 113,"ghi" },
                { 112,"def" },
                { 114,"pqr" },

            };

            students.Add(111, "abc");
            students.Add(115, "pqr");

            Console.WriteLine("Keys in the Sorted distonary");
            foreach(int key in students.Keys)
            {
                Console.WriteLine(key);
            }
            Console.WriteLine("Values in the Sorted Dictonary");
            foreach(string value in students.Values)
            {
                Console.WriteLine(value);
            }
            Console.WriteLine("Key and values pairs");

            foreach(KeyValuePair<int,string> kvp in students)
            {
                Console.WriteLine(kvp);
            }


            Console.WriteLine("Key value pairs");

            foreach (int key in students.Keys)
            {
                Console.WriteLine($"{key}===>{students[key]}");
            }

        }
    }
}
