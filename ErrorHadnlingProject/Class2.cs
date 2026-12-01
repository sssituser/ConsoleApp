using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErrorHadnlingProject
{
    internal class Class2
    {
        static void Main (string[] args)
        {
            while (true)
            {
                try
                {
                    Console.Write("Enter Age : ");
                    int age = int.Parse(Console.ReadLine());
                    if(age<0 || age > 110)
                    {
                        throw new InvalideAgeException();
                    }
                    else
                    {
                        Console.WriteLine("Your age is added to the database");
                    }

                }
                catch(Exception e)
                {
                    Console.WriteLine($"Error Occured : {e}");
                }
            }
        }
    }
}
