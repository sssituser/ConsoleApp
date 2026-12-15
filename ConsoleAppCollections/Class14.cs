using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class14
    {
        static void Main (string[] args)
        {
            HashSet<int> set1 = new HashSet<int>()
            {
                1,2,3, 4
            };
            HashSet<int> set2 = new HashSet<int>()
            {
                3,4,5,6
            };
            Console.WriteLine("elements after union");
            foreach(int i in set1.Union(set2))
            {
                Console.WriteLine(i);
            }

            IEnumerable<int> set3 =set1.Union(set2);
            Console.WriteLine("Elemets in the set3");
            foreach(int k in set3)
            {
                Console.WriteLine(k);
            }
            Console.WriteLine("Elements in the Set-1");
            foreach(int i in set1)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("Elements in the Set-1 after unionwith set2");
            set1.UnionWith(set2);
            foreach (int i in set1)
            {
                Console.WriteLine(i);
            }

         IEnumerable<int> set4= set1.Intersect(set2);
            Console.WriteLine("common elements in set1 and set2 is seet4");
            foreach(int k in set4)
            {
                Console.WriteLine(k);
            }

        }
    }
}
