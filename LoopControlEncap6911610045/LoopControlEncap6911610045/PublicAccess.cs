using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LoopControlEncap
{
    class access
    {
        // String Variable declared as public
        public string name;
        // Public method
        public void print()
        {
            Console.WriteLine("\nMy name is " + name);
        }
    }

    class PublicAccess
    {
        static void Main(string[] args)
        {
            access ac = new access();
            Console.Write("Enter your name:  ");
            // Accepting value in public variable that is outside the class
            ac.name = Console.ReadLine();
            ac.print();

            Console.ReadLine();
        }
    }
}
