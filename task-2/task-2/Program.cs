using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating object of Calculator
            Calculator calc = new Calculator();

            // Calling welcome method
            calc.PrintWelcome();

            // Calling Add
            int sum = calc.Add(10, 20);
            Console.WriteLine("Addition: " + sum);

            // Calling Multiply (both parameters)
            int product1 = calc.Multiply(5, 4);
            Console.WriteLine("Multiplication (5 * 4): " + product1);

            // Calling Multiply with default second parameter
            int product2 = calc.Multiply(7);
            Console.WriteLine("Multiplication with default parameter (7 * 1): " + product2);

        }
    }
}
