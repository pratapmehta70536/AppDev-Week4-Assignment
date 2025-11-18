using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ----------------------------
            // 1) User Input + Enum Logic
            // ----------------------------

            Console.Write("Enter a day: ");
            string day = Console.ReadLine().Trim().ToLower();

            DayType type;

            if (day == "friday" || day == "saturday")
                type = DayType.Weekend;
            else
                type = DayType.Weekday;

            Console.WriteLine($"It is: {type}");

            // ----------------------------
            // 2) Book object + With + Deconstruct
            // ----------------------------

            Book b1 = new Book("C# Programming", "Pratap Mehta", 999.99);

            // Instead of "with expression", call With() method
            Book b2 = b1.With(title: "Advanced C# Concepts", price: 1299.50);

            Console.WriteLine("\n--- First Book ---");
            Console.WriteLine($"Title: {b1.title}");
            Console.WriteLine($"Author: {b1.author}");
            Console.WriteLine($"Price: {b1.price}");

            var (title, author, price) = b2;

            Console.WriteLine("\n--- Second Book (After Deconstruction) ---");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Price: {price}");

        }
    }
}
