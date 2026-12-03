using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoopControlEncap
{
    class InternalRectangle
    {
        static void Main(string[] args)
        {
            Rectangle2 r = new Rectangle2();
            r.length = 4.5;
            r.width = 3.5;
            r.Display();
            Console.ReadLine();
        }
    }
}
