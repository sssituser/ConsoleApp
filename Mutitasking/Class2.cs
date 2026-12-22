using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Security.Policy;
namespace Mutitasking
{
    internal class Class2
    {
        static void Main (string[] args)
        {

           Type t = typeof (Game);

            Console.WriteLine($"Namesapce Name : {t.Assembly}");
            Console.WriteLine($"Methods Count : {t.GetMethods().Count()}");
            Console.WriteLine($"Fields Count : {t.GetFields().Count()}");
        }
    }
}
