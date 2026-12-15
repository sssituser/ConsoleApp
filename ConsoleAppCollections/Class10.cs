using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class10
    {
        static void Main (string[] args)
        {
            List<int> list = new List<int> ()
            {
                10,8,5,7,4,6,1,2,9,3
            };
            Console.WriteLine("=====Numbers in the List============");

            foreach (int i in list)
            {
                Console.WriteLine(i);
            }
            list.Sort();
            Console.WriteLine("============List Elements After Sorting======");

            foreach (int i in list)
            {
                Console.WriteLine(i);
            }



        }
    }
}
