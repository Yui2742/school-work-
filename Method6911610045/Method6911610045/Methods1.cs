using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroOOP
{
    class Method1
    {
        static void Main()
        {
            WelcomeMessage();	//Calling method WelcomeMessage()
            Console.WriteLine("Hello");
            Console.ReadLine();
        }
        public static void WelcomeMessage()
        {
            Console.WriteLine("Welcome");
            Console.WriteLine("It's a pleasure to serve you");
            Console.WriteLine("Enjoy the program");
        }
    }
}

