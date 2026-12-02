using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroOOP
{
    class accept //Creating 1st. class
    {
        public string name;
        public void acceptdetails()
        {
            Console.Write("Enter your name:\t");
            name = Console.ReadLine();
        }
    }

    class print // Creating 2nd class
    {
        public void printdetails()
        {
            //Creating object of 1st. class
            //Answer here1
            accept a = new accept();
            //executing method of 1st class.
            // Answer here2
            a.acceptdetails();
            //Printing value of name variable
            // Answer here3
            Console.WriteLine(a.name);
        }
    }
    class OOPEX3 //Creating 3rd class
    {
        static void Main(string[] args)
        {
            print p = new print();
            p.printdetails();
            Console.ReadLine();
        }
    }
}
