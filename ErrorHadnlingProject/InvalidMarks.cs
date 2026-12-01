using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErrorHadnlingProject
{
    internal class InvalidMarks : Exception
    {
        public InvalidMarks ()
        {
            
        }
        public InvalidMarks (string Message):base(Message)
        {
            
        }
    }
}
