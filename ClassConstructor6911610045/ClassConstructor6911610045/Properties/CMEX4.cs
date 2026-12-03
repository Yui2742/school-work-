using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassCon
{
class CMEX4
    {
        public string species;
        
        public CMEX4(string speciesName)
        {
            //Assign species with speciesName
            species = speciesName;
            

        }
        static void Main(string[] args)
        {
            //Create an object Dog
            CMEX4 dog = new CMEX4("A");
            Console.WriteLine(dog.species);


            //Print Dog's species as Husky

            Console.ReadLine();
        }
    }
}