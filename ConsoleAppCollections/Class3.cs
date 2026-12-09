using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class3
    {
        static void Main (string[] args)
        {
            Stack s = new Stack();
            s.Push(10);
            s.Push(5.6);
            s.Push("abc");
            s.Push(true);
            s.Push('a');

            Console.WriteLine("Stack elements are");
            foreach(object ob in s)
            {
                Console.WriteLine(ob);
            }
        }
    }
}
