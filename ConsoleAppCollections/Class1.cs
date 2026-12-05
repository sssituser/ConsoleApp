using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
namespace ConsoleAppCollections
{
    internal class Class1
    {
        static void Main (string[] args)
        {
            Stack s = new Stack();
            Menu:
            Console.Write("1.Push\n2.Pop\n3.Peek\n4.Count\n5.Show\n6.Check\nEnter Your choice : ");
            int choice = int.Parse(Console.ReadLine());
            Console.Clear();
            switch (choice)
            {
                case 1:
                    Console.Write("Enter Element : ");
                    int num =int.Parse(Console.ReadLine());
                    s.Push(num);
                    goto Menu;
                case 2:
                    if (s.Count == 0)
                    {
                        Console.WriteLine("Numbers not Present the Stack");
                    }
                    else
                    {
                        Console.WriteLine($"Deleted Element is : {s.Pop()}");
                    }
                    goto Menu;
                case 3:
                    if (s.Count == 0)
                    {
                        Console.WriteLine("Numbers not Present the Stack");
                    }
                    else
                    {
                        Console.WriteLine($"Top element in the stack is :{s.Peek()}");
                    }
                    goto Menu;
                case 4:
                    if (s.Count == 0)
                    {
                        Console.WriteLine("Numbers not Present the Stack");
                    }
                    else
                    {
                        Console.WriteLine($"No of elements in the Stack are : {s.Count}");
                    }
                    goto Menu;
                case 5:
                    if (s.Count == 0)
                    {
                        Console.WriteLine("Numbers not Present the Stack");
                    }
                    else
                    {
                        Console.WriteLine("Numbers Present in the Stack are");
                        foreach(int i in s)
                        {
                            Console.WriteLine(i);
                        }
                    }
                    goto Menu;
                case 6:
                    
                    if (s.Count == 0)
                    {
                        Console.WriteLine("Numbers not Prsenent in the stack");
                    }
                    else
                    {
                        Console.Write("Enter Element to Searched...");
                        num = int.Parse(Console.ReadLine());
                        if (s.Contains(num))
                        {
                            Console.WriteLine($"{num} is present in the stack");
                        }
                        else
                        {
                            Console.WriteLine($"{num} not Present the in the stack");
                        }
                    }
                    goto Menu;
                default:
                    Console.WriteLine("Invalid choice....");
                    goto Menu;
            }
        }
    }
}
