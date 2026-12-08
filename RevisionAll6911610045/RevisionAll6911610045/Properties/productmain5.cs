using System;
using System.Security.Cryptography.X509Certificates;

namespace Revisionall
{
    class productmain5
    {
        
        static void Main(string[] args)
        {
            //create an object of ProductDetails
            ProductDetails a = new ProductDetails();
            //assign values to productName and price
            a.productName = "Mouse";
            a.price = 500;
            //call DisplayDiscount() method
            a.DisplayDiscount();

            Console.ReadLine();
        }
    }
}
