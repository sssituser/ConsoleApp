using System;
using System.Threading;

namespace Mutitasking
{
    class Game
    {
      public  string name;
        public Game (string name)
        {
            this.name= name;
        }
        public void Play ()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{name} Played at {i} Time");
                Thread.Sleep(3000);
            }
        }
    }
    internal class Class1
    {
        static void Main (string[] args)
        {
            Game p1 = new Game("abc");
            Game p2 = new Game("def");
            

            Thread th1 = new Thread(p1.Play); // unstarted state
            Thread th2 = new Thread(p2.Play); // unstarated state
            
            th1.Name = "First Thread";
            th2.Name = "Seconda Thread";

            th1.Priority = ThreadPriority.Highest   ;
            th2.Priority = ThreadPriority.Lowest;
            Console.WriteLine($"{th1.Name}    {th2.Name}");

            th1.Start();  // Read state
            th1.Join(9000);
            th2.Start();   // Read state
            th1.Abort();
        }
    }
}
