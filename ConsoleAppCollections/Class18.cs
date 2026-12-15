using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    //Create a console application which reads a name and displays
    // frequency of the characters.
    internal class Class18
    {
        static void Main (string[] args)
        {
            Console.Write("Enter Name : ");
            string name = Console.ReadLine();
            
                        /*
                         * a - 2
                         * k - 1
                         * m - 1
                         * n - 1
                         * r - 2
                         * u - 2
                         */
            
             SortedList<char, int> frq = new SortedList<char, int>();

           foreach(char key in name) //aruna
            {
                if (frq.ContainsKey(key))
                {
                    int val = frq[key];
                    frq.Remove(key);
                    frq.Add(key, val + 1);
                }
                else
                {
                    frq.Add(key, 1);
                }
            }

            Console.WriteLine("Frequency of characters ");
            foreach(KeyValuePair<char,int> kvp in frq)
            {
                Console.WriteLine(kvp);
            }
        }
    }
}
