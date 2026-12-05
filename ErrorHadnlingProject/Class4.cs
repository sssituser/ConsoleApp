using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErrorHadnlingProject
{
    internal class Class4
    {
        static void Main (string[] args)
        {
            while (true)
            {
                try
                {
                    Console.Write("Enter num1 : ");
                    int num1 = int.Parse(Console.ReadLine());

                    Console.Write("Enter num2 : ");
                    int num2 = int.Parse(Console.ReadLine());

                    Console.WriteLine($"Sum : {num1 + num2}");
                    Console.WriteLine($"Quo : {num1 / num2}");
                }
                catch(FormatException ) 
                {
                    Console.WriteLine($"Enter numbers with out decimal values");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine($"num2 can't be zero");
                }
            }


        }
    }
}
