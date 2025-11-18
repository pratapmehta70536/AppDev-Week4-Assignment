using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ParameterDemo obj = new ParameterDemo();

            // Calling Increase(ref)
            int value = 20;
            obj.Increase(ref value);
            Console.WriteLine("After Increase: " + value);

            // Calling GetFullName(out)
            obj.GetFullName(out string fullName);
            Console.WriteLine("Full Name: " + fullName);

            // Calling SumAll(params)
            int total = obj.SumAll(5, 10, 20, 15);
            Console.WriteLine("Sum of all numbers: " + total);

        }
    }
}
