using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class4
    {
        static void Main (string[] args)
        {

            ArrayList arr = new ArrayList();
            arr.Add(10);
            arr.Add(3.4);
            arr.Add("abc");
            arr.Add(true);
            arr.Add(10);


            Console.WriteLine($"No of elements in the arraylist : {arr.Count}");

            foreach(object ob in arr)
            {
                Console.WriteLine(ob);
            }

            Console.WriteLine($"First element in the arraylist : {arr[0]}");
            Console.WriteLine($"Second element in the arraylist : {arr[1]}");
            Console.WriteLine($"Last element in the arraylist : {arr[4]}");
            arr.Remove(10);
            Console.WriteLine("After deleting one element in the array");
            foreach (object ob in arr)
            {
                Console.WriteLine(ob);
            }

            arr.RemoveAt(2);
            Console.WriteLine("Array List elements");
            foreach (object ob in arr)
            {
                Console.WriteLine(ob);
            }


        }
    }
}
