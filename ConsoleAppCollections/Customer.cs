using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Customer : IComparable<Customer>
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerContact { get; set; }
        public Customer (int CustomerId, string CustomerName, string CustomerContact)
        {
            this.CustomerId = CustomerId;
            this.CustomerName = CustomerName;
            this.CustomerContact = CustomerContact;
        }
        public override string ToString ()
        {
            return $"{CustomerId}\t{CustomerName}\t{CustomerContact}";
        }

        public int CompareTo (Customer other)
        {
            //if (this.CustomerId < other.CustomerId)
            //{
            //    return -1 ;
            //}
            //if (this.CustomerId >other.CustomerId)
            //{
            //    return 1;
            //}
            //return 0;
            return this.CustomerName.CompareTo (other.CustomerName) ;
        }
    }
}
