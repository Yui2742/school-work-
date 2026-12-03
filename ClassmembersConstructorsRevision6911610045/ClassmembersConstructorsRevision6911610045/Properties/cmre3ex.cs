using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassMemberRevision
{
    internal class cmre3ex
    {
        public string species;

        public cmre3ex()
        {
            //Assign bag brand
            species = "D";

        }
        static void Main(string[] args)
        {
            //Create an object Bag
            cmre3ex bag = new cmre3ex();
            
            //Print Bag's brand
            Console.WriteLine(bag.species);
            Console.ReadLine();
        }
    }
}
