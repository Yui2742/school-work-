using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassCon
{
class CMEX2
    {
        string species;
        int legs;

        public void characteristic() //method
        {
            //Print a dog characteristic here
            Console.WriteLine("dog is gay ");
            
        }
        static void Main(string[] args)
        {
            //Create an object Dog
            CMEX2 dog = new CMEX2();
            
            //Assign values to species 
            dog.species = "dog";

            //Print Dog's species and call a method characteristic() 
            Console.WriteLine("Dog species : " + dog.species);
            dog.characteristic();

            Console.ReadLine();
        }
    }
}