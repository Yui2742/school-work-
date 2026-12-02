using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroOOP
{
    class calculation
    {
        static int num1, num2, result;
        public static void add()
        {

            // Add your code here 
            // 1. Accept num1
            Console.WriteLine("Enter num1 : ");
            num1 = Convert.ToInt32(Console.ReadLine());

            // 2. Accept num2
            Console.WriteLine("Enter num2 : ");
            num2 = Convert.ToInt32(Console.ReadLine());
            // 3. result = num1 + num2;
            result = num1 + num2;

            // 4. print result
            Console.WriteLine("Sum of {0} and {1} = {2}", num1, num2, result);
        }

    }
    class OOPEX5
    {
        static void Main(string[] args)
        {
            // calling calculation.add()
            calculation.add();
            Console.ReadLine();

            
        }
    }
}
