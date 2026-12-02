using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodRevision
{
    internal class methodre1ex
    {
        class twonum
        {
            public int num1 = 5;
            public int num2 = 9;
            //declare num2 as 9
        }
        static void Main(string[] args)
        {
            //add num1 and num2
            twonum a = new twonum();
            int sum = a.num1 + a.num2;
            //print the addition product
            Console.WriteLine("The sum number of " + a.num1 + " and " + a.num2 + " is " + sum);
            Console.ReadLine();
        }
    }
}
