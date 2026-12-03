using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoopControlEncap
{
    class Rectangle2
    {
        //member variables
        internal double length;
        internal double width;

        internal double GetArea()
        {
            return length * width;
        }
        internal void Display()
        {
            Console.WriteLine("Length: {0}", length);
            Console.WriteLine("Width: {0}", width);
            Console.WriteLine("Area: {0}", GetArea());
        }
    }//end class Rectangle
}
