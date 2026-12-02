using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroOOP
{
    class CallingMethodEx
    {
        string name, city;
        int age;

        public void acceptdetails()
        {
            Console.Write("\nEnter your name: ");
            name = Console.ReadLine();

            Console.Write("\nEnter Your City: ");
            city = Console.ReadLine();

            //Put the code to accept the age here
        }

        public void printdetails()
        {
            Console.Write("\n\n====================");
            Console.Write("\nName:\t" + name);
            Console.Write("\nCity:\t" + city);
            // put the code to prince the age here
            Console.Write("\n====================\n");
        }

        static void Main(string[] args)
        {
            //Put the code to create object of class Program
            //Put the code to call method acceptdetails()
            //Put the code to call method printdetails()
            Console.ReadLine();
        }
    }
}
