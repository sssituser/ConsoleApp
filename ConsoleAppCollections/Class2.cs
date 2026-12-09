using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCollections
{
    internal class Class2
    {
        static void Main (string[] args)
        {

            Queue queue = new Queue ();
            while (true)
            {
                Console.Write("1.Insert\n2.Delete\n3.Peek\n4.Contains\n5.Count\n6.Show\nEnter Your choice :");
                int ch = int.Parse (Console.ReadLine ()); 
                switch (ch)
                {
                    case 1:
                        Console.Write("Enter a value : ");
                        int data = int.Parse (Console.ReadLine ());
                        queue.Enqueue (data);
                        Console.WriteLine("Data Inserted In The Queue");
                        break;
                    case 2:
                        if (queue.Count > 0)
                        {
                            Console.WriteLine($"Delete element is :{queue.Dequeue()}");
                        }
                        else
                        {
                            Console.WriteLine("Data Not Present in the Queue");
                        }
                        break;
                    case 3:
                        if (queue.Count > 0)
                        {
                            Console.WriteLine($"Peek Element in the Queue : {queue.Peek()}");
                        }
                        else
                        {
                            Console.WriteLine("Data Not Present in the Queue");
                        }
                        break;
                    case 4:
                        if(queue.Count> 0)
                        {
                            Console.Write("Enter Element to be searched : ");
                            data = int.Parse(Console.ReadLine ());
                            if (queue.Contains(data))
                            {
                                Console.WriteLine("Data Present in the Queue");
                            }
                            else
                            {
                                Console.WriteLine("Data is Not Present in the Queue");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Data Not Present in the Queue");
                        }
                        break;
                    case 5:
                        if(queue.Count > 0)
                        {
                            Console.WriteLine($"No of Element in the Queue are : {queue.Count}");
                        }
                        else
                        {
                            Console.WriteLine("Data Not Present in the Queue");
                        }
                        break;

                    case 6:
                        if (queue.Count > 0)
                        {
                            Console.WriteLine("------Elements in the Queue Are--------");
                            foreach(int item in queue)
                            {
                                Console.Write($"{item}  ");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Data is Not Present in th Queue");
                        }

                        break;
                    default:
                        Console.WriteLine("Invalide choice...");
                        break;
                }
                
            }
            
        }
    }
}
// Enque() - Insert Dequeue - Delete  Peek - Displays the element to be deleted
// contains - to check the data