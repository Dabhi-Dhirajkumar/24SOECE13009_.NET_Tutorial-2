using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24SOECE13009_.NET_Tutorial_2
{
    internal class T_2_10
    {
        public static int matSearch(int[,] mat, int N, int M, int X)
        {
            int i = 0;        // Start from first row
            int j = M - 1;    // Start from last column

            while (i < N && j >= 0)
            {
                if (mat[i, j] == X)
                    return 1;
                else if (mat[i, j] > X)
                    j--;  // Move left
                else
                    i++;  // Move down
            }
            return 0;  // Not found
        }

        static void Main(string[] args)
        {
            // Example 1
            int[,] mat1 = {
            { 3, 30, 38 },
            { 44, 52, 54 },
            { 57, 60, 69 }
        };
            Console.WriteLine(matSearch(mat1, 3, 3, 62));  // Output: 0

            // Example 2
            int[,] mat2 = {
            { 18, 21, 27, 38, 55, 67 }
        };
            Console.WriteLine(matSearch(mat2, 1, 6, 55));  // Output: 1
        }
    }

}

