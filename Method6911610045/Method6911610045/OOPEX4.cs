using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace IntroOOP
{
    class number
    {
        // Create static variable
        
        public static int num;
        //Create static method

        public static void power()
        {
            Console.WriteLine("Power of {0} = {1}", num, num * num);
            
        }
        public static void num2()
        { 
            Console.WriteLine("Double of {0} = {1}", num, num * 2);
            
        }
    }
    class OOPEX4
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number\t");
            number.num = Convert.ToInt32(Console.ReadLine());
            number.power();
            number.num2();
        }
    }
}

