using System;

namespace Inheritance
{
    class A
    {
       protected int num1, num2;
       public void ReadNums ()
        {
            Console.Write("Enter num1 : ");
            num1=int.Parse(Console.ReadLine());
            Console.Write("Enter num2 : ");
            num2 = int.Parse(Console.ReadLine());
        }
    }

    class B : A
    {
        public void GetNums ()
        {
            Console.WriteLine($"num1 = {num1}\tnum2 = {num2}");
        }
        public void Sum ()
        {
            Console.WriteLine($"Sum is : {num1+num2}");
        }
    }

    interface Ifc
    {
        void Div ();
        void Rem ();
    }

    class C : B,Ifc
    {
        public void Sub ()
        {
            Console.WriteLine($"Sub is : {num1-num2}");

        }
        public void Mul ()
        {
            Console.WriteLine($"Mul is : {num1 * num2}");

        }
        public void Div ()
        {
            Console.WriteLine($"Quo is : {num1 / num2}");

        }
        public void Rem ()
        {
            Console.WriteLine($"Rem is : {num1 % num2}");

        }
    }

    internal class Class9
    {
        static void Main (string[] args)
        {
            C p=new C();
            p.ReadNums();
            p.GetNums();
            p.Sum();
            p.Sub();
            p.Mul();
            p.Div();
            p.Rem();
        }
    }
}
