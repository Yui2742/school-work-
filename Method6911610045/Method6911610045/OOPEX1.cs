using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroOOP
{
class OOPEX1
    {
        string size = "Size M";

        static void Main(string[] args)
        {
           
            //Please create an object size
            OOPEX1 oo = new OOPEX1();
            //Print shirt size here
            Console.WriteLine("Shirt size is "+oo.size);
            Console.ReadLine();
        }
    }
}