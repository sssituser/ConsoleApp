using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppConstructorInheritance
{
    internal class Class2
    {
        static void Main (string[] args)
        {
            Console.WriteLine("==================Customer-1 Object================");
            Address address = new Address("1-2-4","KPHB","500085");
            Customer c1 = new Customer(111,"JayaSimha","99999999",address);
            c1.GetCustomerDetails();
            Console.WriteLine("==================Customer-2 Object================");
            Customer c2 = new Customer(112, "Suguna", "88888888", new Address("1-2-7", "HI-Tech City", "500075"));
            c2.GetCustomerDetails();
        }
    }
}
