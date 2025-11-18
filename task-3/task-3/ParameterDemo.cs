using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_3
{
    internal class ParameterDemo
    {
        // 1. Increase using ref parameter
        public void Increase(ref int number)
        {
            number += 10;
        }

        // 2. GetFullName using out parameter
        public void GetFullName(out string fullname)
        {
            fullname = "Pratap Mehta";   // assign your full name
        }

        // 3. SumAll using params
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int n in numbers)
            {
                sum += n;
            }
            return sum;
        }
    }
}
