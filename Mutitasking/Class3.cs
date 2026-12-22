using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mutitasking
{
    internal class Class3
    {
        static void Main (string[] args)
        {
            Console.WriteLine("Program Started");
            DownLoadFile();
            Console.WriteLine("Program Completed");
        }
        public static void DownLoadFile ()
        {
            Console.WriteLine("Downloading the File");
            Thread.Sleep(5000);
            Console.WriteLine("File Dowloanded");

        }
    }
}
