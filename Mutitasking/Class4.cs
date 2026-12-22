using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mutitasking
{
    internal class Class4
    {
        static async Task Main (string[] args)
        {
            Console.WriteLine("Program Started");
                    Task downloadtask = DownLoadFile();
            Task ReadingTask = ReaddFile();
            Console.WriteLine("Doing Other work");
            Console.WriteLine("Learning");
            Console.WriteLine("Eating");
            await downloadtask;
            await ReadingTask;
            Console.WriteLine("Program Completed");
           }
        public static async Task DownLoadFile ()
        {
            Console.WriteLine("Downloading the File");
           await  Task.Delay(10000);
            Console.WriteLine("File Dowloanded");

        }
        public static async Task ReaddFile ()
        {
            Console.WriteLine("Readading  File started");
            await Task.Delay(10000);
            Console.WriteLine("Reading Completed");

        }
    }
}
