using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppConstructorInheritance
{
    internal class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        public string CustomerContct { get; set; }

        public Address Address { get; set; }

        public Customer (int CustomerId, string CustomerName, string CustomerContct, Address Address)
        {
            this.CustomerId = CustomerId;
            this.CustomerName= CustomerName;
            this.CustomerContct= CustomerContct;
            this.Address = Address;
        }

        public void GetCustomerDetails ()
        {
            Console.WriteLine($"Customer ID : {CustomerId}");
            Console.WriteLine($"Customer Name : {CustomerName}");
            Console.WriteLine($"Customer Contact : {CustomerContct}");
            Address.GetAddress();
        }
    }
}
