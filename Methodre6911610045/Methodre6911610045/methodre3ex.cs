using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodRevision
{
    internal class methodre3ex
    {
        static void Main(string[] args)
        {
            //call calculatecirarea
            calculatecirarea();
        }
        public static void calculatecirarea()
        {
            double PI = 3.1416;
            //ask use to type radius
            Console.WriteLine("Input radius : ");
            
            double r = Convert.ToDouble(Console.ReadLine());
            //print the circle area
            double result = PI * r * r;
            Console.WriteLine("Circle Area = " + result);
        }
    }
}
