using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24SOECE13009_.NET_Tutorial_2
{
    internal class T_2_3
    {
        static void Main(string[] args)
        {
            string firstName = "Dabhi";   // Use string instead of char
            string lastName = "Dhirajkumar";

            Console.WriteLine("Name: " + firstName + " " + lastName);

            Console.WriteLine("Please enter a new first name:");
            firstName = Console.ReadLine();   // Read user input

            Console.WriteLine("New name: " + firstName + " " + lastName);

            Console.ReadLine();
        }

    }
}

