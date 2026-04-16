using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    class Program
    {
        // The entry point of your program
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // 'args' allows you to read command-line arguments
            if (args.Length > 0)
            {
                Console.WriteLine($"Argument received: {args[0]}");
            }
        }
    }
}
