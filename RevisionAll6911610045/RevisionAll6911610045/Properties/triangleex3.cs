using System;
using System.Diagnostics;

namespace Revisionall
{
    class triangleex3
    {
        
        //define public method CalculateTriangleArea(double b, double h)
        //formula: 0.5 * b * h
        public double CalculateTriangleArea(double b, double h)
        { 
        return  0.5 * b * h;
        }

        static void Main(string[] args)
        {
            //accept baseLength and height from user
            Console.WriteLine("Input b ");
            double b = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Input h");
            double h = Convert.ToDouble(Console.ReadLine());
            //create Triangle object and call CalculateTriangleArea
            triangleex3 a = new triangleex3();
            
            
            //print triangle area
            Console.WriteLine("Triangle Area : "+a.CalculateTriangleArea(h, b));

            Console.ReadLine();
        }
    }
}
