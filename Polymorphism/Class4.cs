using System;


namespace Polymorphism
{
    class Sample
    {
        public virtual void Show (int x)
        {
            Console.WriteLine($"x square is : {x*x}");
        }
        public void Display ()
        {
            Console.WriteLine("Hi Iam Display method from class Sample");
        }
    }

    class Simple :Sample
    {
        public override void Show (int x)
        {
            Console.WriteLine($"x cube is : {x*x*x}");
        }
        public void Hi ()
        {
            Console.WriteLine("Hi Iam Hi method from class simple");
        }
    }


    internal class Class4
    {
        static void Main (string[] args)
        {
            Sample p;
            p = new Simple ();
            p.Show(5);   /// cube
            p.Display();
            p = new Sample();
            p.Show(5); /// square
           
        }
    }
}
