using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24SOECE13009_.NET_Tutorial_2
{
    internal class T_2_6
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("You entered the following {0} command line arguments:", args.Length);

            // Missing statements → print arguments
            for (int i = 0; i < args.Length; i++)        // Missing statement-1
            {                                            // Missing statement-2
                Console.WriteLine(args[i]);              // Missing statement-3
            }                                            // Missing statement-4
        }
    }
}

