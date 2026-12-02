using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroOOP
{
    class methodLine
    {
        static void Main()
        {
            prinstars();
            Console.WriteLine("\tObject Oriented Programming");
            prinstars();
            Console.ReadLine();
        }
        public static void prinstars()
        {
            for (int x = 0; x <= 45; x++)
            {
                Console.Write('*');
            }
            Console.WriteLine();
        }
            
        
    }
}