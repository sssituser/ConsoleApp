using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppConstructorInheritance
{
    internal class Address
    {
        string hno;
        string area;
        string pin;
        public Address (string hno,string area,string pin)
        {
            this.hno = hno;
            this.area = area;
            this.pin = pin;
        }
        public void GetAddress ()
        {
            Console.WriteLine($"House No :{hno}\nArea : {area}\nPincode : {pin}");
        }
    }
}
