using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class13
    {
        static void Main (string[] args)
                {
            HashSet<int> hs = new HashSet<int>()
            {
                10,40,30,9,20,50,80,60,90
            };
            hs.Add(90);

            foreach (int element in hs)
            {
                Console.WriteLine(element);
            }
            Console.WriteLine($"Total elements in the List : {hs.Count}");
            hs.Clear();
            Console.WriteLine($"Total elements in the List after callin clear : {hs.Count}");
            int num = 200;
            Console.WriteLine($"{num} is Deleted from HashSet : {hs.Remove(num)}");
            Console.WriteLine("-------------Eelements after deleting----------");
            foreach (int element in hs)
            {
                Console.WriteLine(element);
            }
        }
    }
}
