using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24SOECE13009_.NET_Tutorial_2
{
    internal class T_2_4
    {
        static void Main(string[] args)
        {
            // Input two numbers
            Console.Write("Enter first number (A): ");
            int A = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number (B): ");
            int B = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\n===== Arithmetic Operators =====");
            Console.WriteLine("A + B = " + (A + B));
            Console.WriteLine("A - B = " + (A - B));
            Console.WriteLine("A * B = " + (A * B));
            Console.WriteLine("A / B = " + ((float)A / B)); // cast to float
            Console.WriteLine("A % B = " + (A % B));

            Console.WriteLine("\n===== Relational Operators =====");
            Console.WriteLine("A > B : " + (A > B));
            Console.WriteLine("A < B : " + (A < B));
            Console.WriteLine("A == B : " + (A == B));
            Console.WriteLine("A != B : " + (A != B));
            Console.WriteLine("A >= B : " + (A >= B));
            Console.WriteLine("A <= B : " + (A <= B));

            Console.WriteLine("\n===== Logical Operators =====");
            bool x = true, y = false;
            Console.WriteLine("x && y = " + (x && y));
            Console.WriteLine("x || y = " + (x || y));
            Console.WriteLine("!x = " + (!x));

            Console.WriteLine("\n===== Bitwise Operators =====");
            Console.WriteLine("A & B = " + (A & B));
            Console.WriteLine("A | B = " + (A | B));
            Console.WriteLine("A ^ B = " + (A ^ B));
            Console.WriteLine("~A = " + (~A));
            Console.WriteLine("A << 1 = " + (A << 1));
            Console.WriteLine("A >> 1 = " + (A >> 1));

            Console.WriteLine("\n===== Assignment Operators =====");
            int C = A;
            Console.WriteLine("C = A : " + C);
            C += B; Console.WriteLine("C += B : " + C);
            C -= B; Console.WriteLine("C -= B : " + C);
            C *= B; Console.WriteLine("C *= B : " + C);
            C /= B; Console.WriteLine("C /= B : " + C);

            Console.WriteLine("\n===== Other Data Types =====");
            float f = 3.14f;
            double d = 99.99;
            decimal dec = 1000.1234m;
            char ch = 'Z';
            string str = "C# Programming";

            Console.WriteLine("Float Value = " + f);
            Console.WriteLine("Double Value = " + d);
            Console.WriteLine("Decimal Value = " + dec);
            Console.WriteLine("Char Value = " + ch);
            Console.WriteLine("String Value = " + str);

            Console.WriteLine("\n===== Conditional Operator =====");
            string result = (A > B) ? "A is greater" : "B is greater or equal";
            Console.WriteLine(result);

            Console.WriteLine("\n===== Increment/Decrement Operators =====");
            Console.WriteLine("A++ = " + (A++));
            Console.WriteLine("Now A = " + A);
            Console.WriteLine("++B = " + (++B));

            Console.ReadLine();
        }

    }
}

