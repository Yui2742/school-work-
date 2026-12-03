using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassMemberRevision
{
    internal class cmre4ex
    {
        public string bag;

        public cmre4ex(string bagBrand)
        {
            //Assign bag as bagBrand
            bag = bagBrand;

        }
        static void Main(string[] args)
        {
            //Create an object cmre4ex
            cmre4ex bag = new cmre4ex("AH");

            //Print bag's brand
            Console.WriteLine(bag.bag);
            Console.ReadLine();
        }
    }
}
