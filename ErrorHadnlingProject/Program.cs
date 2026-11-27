using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErrorHadnlingProject
{
    internal class Program
    {
        static void Main (string[] args)
        {
            while (true)
            {
                try
                {
                    Console.Write("Enter a number : ");
                    byte num = byte.Parse(Console.ReadLine());
                }
                catch
                {

                }
            }
        }
    }
}
