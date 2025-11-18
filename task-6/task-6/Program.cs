using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Ask user for input
            Console.Write("Enter marks obtained: ");
            string marksInput = Console.ReadLine();

            Console.Write("Enter total marks: ");
            string totalInput = Console.ReadLine();

            // Step 2: TryParse to convert input to integers
            bool isMarksValid = int.TryParse(marksInput, out int marks);
            bool isTotalValid = int.TryParse(totalInput, out int total);

            if (!isMarksValid || !isTotalValid || total == 0)
            {
                Console.WriteLine("Invalid input! Please enter valid numbers (Total cannot be 0).");
                return;
            }

            // **Breakpoint 1**: Before calculation
            Console.WriteLine("Debug: Before calculation");

            // Step 3: Calculate percentage
            //double percentage = marks / total * 100;  // <-- Potential issue here

            //Corrected one
            double percentage = ((double)marks / total) * 100;
            Console.WriteLine($"Percentage: {percentage}%");


            // **Breakpoint 2**: After calculation
            Console.WriteLine("Debug: After calculation");

            // Step 4: Print the percentage
            Console.WriteLine($"Percentage: {percentage}%");
        }
    }
}
