using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassCon
{
class CMEX5
    {
        public string species;
        public string color;
        public int legs;
        
        public CMEX5(string speciesName, string colorValue, int Nolegs)
        {
            //Assign species with speciesName, color with colorValue, legs with Nolegs
            species = speciesName;
            color = colorValue;
            legs = Nolegs;

        }
        static void Main(string[] args)
        {
            
            //Create an object Dog
            CMEX5 dog = new CMEX5("name", "black", 4);

            //Print Dog's species, color, and number of legs
            Console.WriteLine(dog.species + " " + dog.color + " " + dog.legs);
            Console.ReadLine();
        }
    }
}