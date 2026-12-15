using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class12
    {
        static void Main (string[] args)
        {
            List<Employee> employees = new List<Employee> ();

        Menu:
            Console.Write("1.Add\n2.Delete\n3.Show\nEnter Your choice : ");
            int cho = int.Parse(Console.ReadLine());

            switch (cho)
            {
                case 1:
                    Console.Write("Enter Employee ID : ");
                    int eid = int.Parse(Console.ReadLine());

                    Console.Write("Enter Emploee Name : ");
                    string ename = Console.ReadLine();

                    Console.Write("Enter Employee Salary : ");
                    int esal = int.Parse(Console.ReadLine());
                    employees.Add(new Employee(eid, ename, esal));
                    Console.WriteLine("Employee Added Successfully..");
                    goto Menu;

                case 2:
                    if (employees.Count > 0)
                    {
                        Console.Write("Enter Employee ID : ");
                        eid = int.Parse(Console.ReadLine());

                        foreach(Employee emp in employees)
                        {
                            if(emp.EmpId== eid)
                            {
                                employees.Remove(emp);
                                Console.WriteLine("Employee deleted");
                                goto Menu;
                            }
                        }
                        Console.WriteLine($"Employee Does't Exists with the given Id : {eid}");
                        
                    }
                    else
                    {
                        Console.WriteLine("Employees List is Empty");
                    }
                    goto Menu;
                case 3:
                    if (employees.Count > 0)
                    {
                        foreach (Employee emp in employees)
                        {
                            Console.WriteLine(emp);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Employees List Is Empty");
                    }
                    goto Menu;

                default:
                    Console.WriteLine("Invalid choice.............");
                    goto Menu;

            }



        }
    }
}
