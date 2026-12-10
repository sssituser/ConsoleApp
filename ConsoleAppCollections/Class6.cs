using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class6
    {
        static void Main (string[] args)
        {
            ArrayList al = new ArrayList();
            int[] array = { 10,50,40,30,20,50};
            al.AddRange(array);

            Console.WriteLine("Array List Elements are");
            foreach(int i in al)
            {
                Console.WriteLine(i);
            }
            al.Reverse();
            Console.WriteLine("Array List Elements In Revererse are");
            foreach (int i in al)
            {
                Console.WriteLine(i);
            }
            al.Sort();
            Console.WriteLine("Array List Elements In Sorted order are");
            foreach (int i in al)
            {
                Console.WriteLine(i);
            }
           
        }
    }
}
