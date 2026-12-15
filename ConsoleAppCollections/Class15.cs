using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class15
    {
        static void Main (string[] args)
        {
            SortedSet<int> set = new SortedSet<int>()
            {
                10,40,30,20,50,70,80,60
            };



            Console.WriteLine("Elements in the Sorted Set");
            foreach (int i in set)
            {
                Console.WriteLine(i);
            }
        
        }
    }
}
