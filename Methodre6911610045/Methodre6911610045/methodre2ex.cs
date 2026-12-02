using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodRevision
{
    internal class methodre2ex
    {
        static void Main(string[] args)
        {
            //print the output here
            fivestars();
            threea();
            fivestars();
            fivestars();
            threea();
            fivestars();

            Console.ReadLine();
        }
        public static void fivestars()
        {
            for (int x = 0; x <= 10; x++)
            {
                Console.Write('*');
            }
            Console.WriteLine();
        }
        public static void threea()
        {

            //print a here

            Console.WriteLine("a");
        }
    }
}
