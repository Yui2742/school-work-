using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodRevision
{
    internal class methodre4ex
    {
        static void Main(string[] args)
        {
            rectangle a = new rectangle();
            //call object
            a.calculaterecarea();
            Console.ReadLine();
        }
        class rectangle
        {
            public void calculaterecarea()
            {
                //accept width
                Console.WriteLine("Input width : ");

                double w = Convert.ToDouble(Console.ReadLine());

                //accept height
                Console.WriteLine("Input height : ");
                double h = Convert.ToDouble(Console.ReadLine());
                //calculate area of rectangle
                double c = w * h;
                Console.WriteLine("rectangle area = " + c);

            }
        }
    }
}
