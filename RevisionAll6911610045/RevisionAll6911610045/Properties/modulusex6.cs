using System;

namespace Revisionall
{
    class modulusex6
    {
        //define public method CheckEvenOdd()

        public void CheckEvenOdd()
        {
            //use a loop to accept 4 integers from the user
            for (int i = 1; i <= 4; i++)
            {
                Console.Write("Enter number " + i + ": ");
                //accept number from users
                int input = Convert.ToInt32(Console.ReadLine());
                //use % modulus operator to check if num is Even or Odd and print the result
                
                
                if (input% 2 == 0)
                {
                    Console.WriteLine("Even");
                }
                else
                {
                    Console.WriteLine("Odd");
                }

            }
        }

        static void Main(string[] args)
        {
            //create NumberChecker object and call CheckEvenOdd()
            modulusex6 a = new modulusex6();
            a.CheckEvenOdd();
            Console.ReadLine();
        }
    }
}