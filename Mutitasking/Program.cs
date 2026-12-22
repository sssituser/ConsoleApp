using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mutitasking
{
    internal class Program
    {
        public static void Test ()
        {
            for(int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Hi Iam Test Method Executed - {i} Time Execute");
            }

        }
        public static void Play ()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Hi Iam Play Method Executed- {i} Time Execute");
            }

        }
        static void Main (string[] args)
        {
            Test();
            Play();
        }
    }
}
