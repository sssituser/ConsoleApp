using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErrorHadnlingProject
{
    internal class InvalideAgeException : Exception
    {
        public InvalideAgeException ()
        {
            
        }
        public InvalideAgeException (string message):base(message)
        {
            
        }
       
    }
}
