using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24SOECE13009_.NET_Tutorial_2
{
    internal class T_2_12
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of elements (N): ");
            int N = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[N];

            Console.WriteLine("Enter {0} elements:", N);
            for (int i = 0; i < N; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("Enter element to search: ");
            int X = Convert.ToInt32(Console.ReadLine());

            int found = 0;   // assume not found
            for (int i = 0; i < N; i++)
            {
                if (arr[i] == X)
                {
                    found = 1;
                    break;
                }
            }

            Console.WriteLine(found);

            Console.ReadLine();
        }
    }
}

