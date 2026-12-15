using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class16
    {
        static void Main (string[] args)
        {
            SortedSet<Customer> custset = new SortedSet<Customer>()
            {
                new Customer(115,"abc","9999999999"),
                new Customer(113,"def","8888888888"),
                new Customer(114,"pqr","9898989898"),
                new Customer(112,"lmn","7878787787"),
                new Customer(110,"stu","8787878787"),
            };
            Console.WriteLine("============================");
            Console.WriteLine("Id\tName\tContact");
            Console.WriteLine("============================");
            foreach (Customer cust in custset)
            {
                Console.WriteLine(cust);
            }

         


        }
    }
}
