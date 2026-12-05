using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Program
    {
        static void Main (string[] args)
        {
            Stack s = new Stack();
            s.Push(10);
            s.Push(34);
            s.Push(50);
            s.Push(80);

            Console.WriteLine("Stack element are");
            foreach (int i in s)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine($"Last Inserted Element is : {s.Peek()}");

            Console.WriteLine($"Deleted element  is {s.Pop()}");

            Console.WriteLine($"Last Inserted Element is : {s.Peek()}");
            Console.WriteLine($"Deleted element  is {s.Pop()}");


            Console.WriteLine("Elements in the stack are");
            foreach (int k in s)
            {
                Console.WriteLine(k);
            }

        }
    }
}
