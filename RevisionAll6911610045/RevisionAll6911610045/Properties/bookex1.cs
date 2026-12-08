using System;

namespace Revisionall
{
    class bookex1
    {
        //declare public fields title and price
        public string book;
        public string book2;
        public double price;
        public double price2;
        public bookex1(string BookTitle, int bookPrice)
        {
        //create parameterized constructor
            book = BookTitle;
            
            price = bookPrice;
            
        }

        static void Main(string[] args)
        {
            //create two Book objects using each constructor
            bookex1 Book1 = new bookex1("C# - ", 250);
            bookex1 Book2 = new bookex1("OOP Design - ", 490);
            //print title and price for both objects
            Console.WriteLine("Book1 "+Book1.book + Book1.price);
            Console.WriteLine("Book2 "+Book2.book + Book2.price);
            Console.ReadLine();
        }
    }
}
