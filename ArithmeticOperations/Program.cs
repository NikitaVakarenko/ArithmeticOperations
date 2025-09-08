using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArithmeticOperations
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Arithmetic Operations
            int a = 10;
            int b = 5;
            // Addition
            int sum = a + b;
            Console.WriteLine($"Sum: {sum}");
            // Subtraction
            int difference = a - b;
            Console.WriteLine($"Difference: {difference}");
            // Multiplication
            int product = a * b;
            Console.WriteLine($"Product: {product}");
            // Division
            if (b != 0)
            {
                double quotient = (double)a / b;
                Console.WriteLine($"Quotient: {quotient}");
            }
            else
            {
                Console.WriteLine("Division by zero is not allowed.");
            }
            // Modulus
            int remainder = a % b;
            Console.WriteLine($"Remainder: {remainder}");
            Console.ReadKey();

            /*Tasks for the topic Operators | Arithmetic operations with numbers in C#
             1. Write a program that calculates the arithmetic mean of two numbers.
             2. Enter three numbers and display the sum and product of these numbers.
            */
            // Task 1: Calculate the arithmetic mean of two numbers
            int num1 = 8;
            int num2 = 12;
            int arithmeticMean = (num1 + num2)/2;
            Console.WriteLine(arithmeticMean);
            Console.ReadKey();
            // Task 2: Enter three numbers and display the sum and product of these numbers
            int n1 = int.TryParse(Console.ReadLine(), out int num) ? num : 0;
            int n2 = int.TryParse(Console.ReadLine(), out num) ? num : 0;
            int n3 = int.TryParse(Console.ReadLine(), out num) ? num : 0;
            int sumOfThree = n1 + n2 + n3;
            int productOfThree = n1 * n2 * n3;
            Console.WriteLine(sumOfThree);
            Console.WriteLine(productOfThree);
            Console.ReadKey();




        }
    }
}
