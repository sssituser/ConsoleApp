using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ErrorHadnlingProject
{
    internal class Class1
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
                    if (num2 == 0)
                    {
                        throw new DivideByZeroException("Hi Iam in if block because  num2 is zero");
                    }
                    Console.WriteLine($"Quo : {num1 / num2}");
                }
               
                catch (FormatException fx)
                {
                    Console.WriteLine("Enter only Integers");
                }
                catch(DivideByZeroException dx)
                {
                    Console.WriteLine($"num2 can't be zero.{dx.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error");
                }
                finally
                {
                    Console.WriteLine("Thanku visit again");
                }
            }

        }
    }
}
