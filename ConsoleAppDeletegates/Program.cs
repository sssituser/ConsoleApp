using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDeletegates
{
    public delegate void DeligateClass (int p1, int p2);
    internal class Program
    {
        static void Main (string[] args)
        {
            Test t =new Test();
            DeligateClass del1 = new DeligateClass(t.Sum);
            DeligateClass del2 = new DeligateClass(t.Sub);
            DeligateClass del3 = new DeligateClass(t.Mul);
            DeligateClass del4 = new DeligateClass(t.Div);
            del1(5, 2);
            del2(5, 2);
            del3(5, 2);
            del4(5, 2);
            DeligateClass del5 = del1 + del2 + del3 + del4;
            del5(7, 2);
        }
    }
}
