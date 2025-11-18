using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Object using default constructor
            Player p1 = new Player();

            // Assign values manually (since default constructor does not set fields)
            p1.playerName = "Default Player";
            p1.level = 1;
            p1.health = 100;

            // Display values
            Console.WriteLine("\n--- Player 1 (Default Constructor) ---");
            Console.WriteLine("Name: " + p1.playerName);
            Console.WriteLine("Level: " + p1.level);
            Console.WriteLine("Health: " + p1.health);

            // Object using parameterized constructor
            Player p2 = new Player("Pratap Mehta", 5, 200);

            // Display values
            Console.WriteLine("\n--- Player 2 (Parameterized Constructor) ---");
            Console.WriteLine("Name: " + p2.playerName);
            Console.WriteLine("Level: " + p2.level);
            Console.WriteLine("Health: " + p2.health);
        }
    }
}
