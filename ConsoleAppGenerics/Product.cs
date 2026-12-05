using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppGenerics
{
    internal class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int ProductPrice { get; set; }

        public override string ToString ()
        {
            return $"Product Info : {ProductId}\t{ProductName}\t{ProductPrice}";
        }
    }
}
