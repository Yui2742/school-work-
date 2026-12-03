using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassMemberRevision
{
    internal class cmre2ex
    {
        double side;
        public void acceptside()
        {
            //acceptside here
            
            side = double.Parse(Console.ReadLine());
            
            
        }
        static void Main(string[] args)
        {
            //Create an object cmre2
            cmre2ex bag = new cmre2ex();

            
            //call acceptside
            bag.acceptside();
            int result = (int)bag.side * 2;

            //Print the area of square
            Console.WriteLine("Result : " + result);

            Console.ReadLine();
        }
    }
}
