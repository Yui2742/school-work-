using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroOOP
{
class OOPEX2
    {
        string size = "Size M";
        string color = "Pink";

        static void Main(string[] args)
        {
            //Please create an object size
            OOPEX2 a = new OOPEX2();
            //Print shirt size here
            Console.WriteLine("Shirt size is " + a.size);
            //Print shirt color here
            Console.WriteLine("Shirt color is " + a.color);
            Console.ReadLine();
        }
    }
}