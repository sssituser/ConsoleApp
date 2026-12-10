using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class5
    {
        static void Main (string[] args)
        {
            ArrayList arraylist = new ArrayList();
        Menu:
            Console.Write("1.Add 2.Remove  3.RemoveAt  4.Count  5.Check  6.Display  Enter Your choice : ");
            int choi = int.Parse(Console.ReadLine());
            Console.Clear();
            switch (choi)
            {
                case 1:
                    Console.Write("Enter Element : ");
                    int num = int.Parse(Console.ReadLine());
                    arraylist.Add(num);
                    Console.WriteLine($"{num} Added Successfully");
                    goto Menu;
                case 2:
                    if (arraylist.Count > 0)
                    {
                        Console.Write("Enter Element : ");
                        num = int.Parse(Console.ReadLine());
                        if (arraylist.Contains(num))
                        {
                            arraylist.Remove(num);
                            Console.WriteLine($"Element {num} Removed Successfully..");
                        }
                        else
                        {
                            Console.WriteLine($"Given element {num}  is not Present in the array list");
                        }

                    }
                    else
                    {
                        Console.WriteLine($"ArrayList is Empty");
                    }
                    goto Menu;
                case 3:
                    if (arraylist.Count > 0)
                    {
                        Console.WriteLine("Enter the Index of the element to Removed: ");
                        int ix = int.Parse(Console.ReadLine());
                        int ele =(int)arraylist[ix];
                        arraylist.RemoveAt(ix);
                        Console.WriteLine($"Element {ele} in the Index {ix} is deleted successfully...");
                    }
                    else
                    {
                        Console.WriteLine($"ArrayList is Empty");
                    }
                    goto Menu;
                case 4:
                    if (arraylist.Count > 0)
                    {
                        Console.WriteLine($"No of Elements in the Array List is : {arraylist.Count}");
                    }
                    else
                    {
                        Console.WriteLine($"ArrayList is Empty");
                    }
                    goto Menu;
                case 5:
                    if (arraylist.Count > 0)
                    {
                        Console.WriteLine("Enter element : ");
                        num = int.Parse(Console.ReadLine());
                        if (arraylist.Contains(num))
                        {
                            Console.WriteLine($"Element {num} Present in the List");
                        }
                        else
                        {
                            Console.WriteLine($"Element {num} is not Present in the List");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"ArrayList is Empty");
                    }
                    goto Menu;
                case 6:
                    if (arraylist.Count > 0)
                    {
                        Console.WriteLine("======Array elements  =========");
                        foreach (int i in arraylist)
                        {
                            Console.WriteLine(i);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"ArrayList is Empty");
                    }
                    goto Menu;
            }




        }
    }
}
