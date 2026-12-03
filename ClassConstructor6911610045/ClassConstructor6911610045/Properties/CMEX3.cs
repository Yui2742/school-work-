using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassCon
{
   class CMEX3
    {
        public string species;



        public CMEX3()
        {
            //Assign species as Husky
            species = "Husky";

           
        }
        static void Main(string[] args)
        {
            //Create an object Dog
            CMEX3 dog= new CMEX3();

            //Print Dog's species as Husky
            Console.WriteLine("Dog species : " + dog.species);
            
            Console.ReadLine();
        }
    }
}