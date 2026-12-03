using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassCon
{
class CMEX1
    {
        string species;
        int legs;

        static void Main(string[] args)
        {

            //Create an object Dog
            CMEX1 dog= new CMEX1();
            dog.species = "dog";
            //Assign values to species and legs
            dog.legs = 4;
            //Print Dog's species and number of legs
            Console.WriteLine("Dog species : " + dog.species);
            Console.WriteLine("Dog leg "+ dog.legs);
            Console.ReadLine();
        }
    }
}