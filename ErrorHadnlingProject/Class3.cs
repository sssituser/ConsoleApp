using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErrorHadnlingProject
{
    internal class Class3
    {
        static void Main (string[] args)
        {
            while (true)
            {
                try
                {
                    Console.Write("Enter Subjec - 1 : Marks : ");
                    int sub1 = int.Parse(Console.ReadLine());

                    Console.Write("Enter Subjec - 2 : Marks : ");
                    int sub2 = int.Parse(Console.ReadLine());

                    Console.Write("Enter Subjec - 1 : Marks : ");
                    int sub3 = int.Parse(Console.ReadLine());
                    if (sub1 < 0 || sub2 < 0 || sub3 < 0 || sub1 > 100 || sub2 > 100 || sub3 > 100)
                    {
                        throw new InvalidMarks();
                    }
                    else if (sub1 < 34 || sub2 < 34 || sub3 < 34)
                    {
                        Console.WriteLine("Stdent Failed");
                    }
                    else
                    {
                        Console.WriteLine("Student Passed");
                    }

                }
                catch (FormatException ex)
                {
                    Console.WriteLine(ex);
                }
                catch (InvalidMarks ex)
                {
                    Console.WriteLine($"Enter Subjet Marks from 0 owards and less than 101 : {ex}");
                }

            }
        }
    }
}
