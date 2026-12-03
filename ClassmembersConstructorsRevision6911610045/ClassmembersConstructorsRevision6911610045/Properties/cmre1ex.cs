using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassMemberRevision
{
    internal class cmre1ex
    {
        string bag;
        double price;

        static void Main(string[] args)
        {
            //Create an object cmre1
            cmre1ex bag = new cmre1ex();
            //Assign values to bag and price
            bag.bag = "black";
            bag.price = 1;
            
            //Print bag brand and price
            Console.WriteLine(bag.bag + bag.price);
            Console.ReadLine();
        }
    }
}
