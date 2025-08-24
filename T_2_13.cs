using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24SOECE13009_.NET_Tutorial_2
{
    internal class T_2_13
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the amount: ");
            int amount = Convert.ToInt32(Console.ReadLine());

            int[] notes = { 2000, 500, 200, 100, 50, 20, 10, 5, 2, 1 };

            Console.WriteLine("\nMinimum number of notes required:");

            foreach (int note in notes)
            {
                int count = amount / note;
                amount = amount % note;
                Console.WriteLine("Notes of Rs.{0} = {1}", note, count);
            }

            Console.ReadLine();
        }
    }
}

