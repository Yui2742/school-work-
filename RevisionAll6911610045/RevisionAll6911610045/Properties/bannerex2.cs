using System;

namespace Revisionall
{
    class bannerex2
    {
        //define public static void lineStar() method to print ************
        
        public static void lineStar()
        {
            Console.WriteLine("**********");
            
        }

        static void Main(string[] args)
        {
            //call lineStar() and print "Welcome C#" and "End Program" with star borders
            lineStar();
            Console.WriteLine("Welcome C#");
            lineStar();
            lineStar();
            Console.WriteLine("End Program");
            lineStar();
            Console.ReadLine();
        }
    }
}
