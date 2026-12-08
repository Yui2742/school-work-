using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevisionAll6911610045.Properties
{
    internal class NumberChecker
    {
        public void CheckEvenOdd()
        {
            for (int i = 1; i <= 4; i++)
            {
                Console.Write("Enter number " + i + ": ");
                int number = Convert.ToInt32(Console.ReadLine());
                if (number % 2 == 0)
                {
                    Console.WriteLine("Even");
                }
                else
                {
                    Console.WriteLine("Odd");
                }
            }
        }
    }
}
