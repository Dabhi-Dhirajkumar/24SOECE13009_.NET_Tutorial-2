using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24SOECE13009_.NET_Tutorial_2
{
    internal class T_2_5
    {
            static void Main(string[] args)
            {
                int[] arr = new int[5];   
                int sum = 0;              

                for (int i = 0; i < 5; i++)
                {
                    Console.Write("Enter Element {0}: ", i);
                    arr[i] = Convert.ToInt32(Console.ReadLine()); 
                }

                for (int i = 0; i < 5; i++)
                {
                    sum = sum + arr[i];  
                }

                Console.WriteLine("Sum of Elements : {0}", sum);

                Console.ReadLine(); 
            }
        
    }
}
