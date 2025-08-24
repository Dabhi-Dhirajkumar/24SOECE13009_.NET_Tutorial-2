using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24SOECE13009_.NET_Tutorial_2
{
    internal class T_2_11
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of elements (N): ");
            int N = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[N];
            int sum = 0;

            Console.WriteLine("Enter {0} elements:", N);
            for (int i = 0; i < N; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
                sum += arr[i];
            }

            Console.WriteLine("Sum of {0} elements = {1}", N, sum);

            Console.ReadLine();
        }
    }

}

