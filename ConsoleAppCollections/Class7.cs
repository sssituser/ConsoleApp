using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class7
    {
        static void Main (string[] args)
        {
            ArrayList al = new ArrayList();
            int[] array = { 10, 50, 40, 30, 20, 50 };
            al.AddRange(array);
            Console.Write("Enter Element to be Searched : ");
            int num = int.Parse(Console.ReadLine());
            if (al.Contains(num))
            {
                Console.WriteLine($"{num} Present In The ArrayList and Index Location is : {al.IndexOf(num)}");
            }
            else
            {
                Console.WriteLine($"{num} Not Present In The ArrayList");
            }

        }
    }
}
