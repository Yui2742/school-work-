using System;

namespace Revisionall
{
    internal class ProductDetails
    {
        //declare variables productName, price
        public string productName ;
        public double price ;


        internal void DisplayDiscount()
        {
            //calculate discount
            // double discountedPrice = price - (price * 0.10);
            double discountedPrice = price - (price * 0.10);
            //print product name
            Console.WriteLine("Product: " + productName);
            //print price
            Console.WriteLine("Original Price: " + price);
            //print discount price
            Console.WriteLine("Price after 10% discount: " +discountedPrice);
        }
    }
}
