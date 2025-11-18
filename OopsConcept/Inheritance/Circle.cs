using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Inheritance
{
    public class Circle
    {
        public double Radius { get; set; }
        public string Color { get; set; }

        public Circle() 
        { 
            this.Radius = 1.0;
            this.Color = "red";

        }
        public Circle(double radius, string color)
        {
            this.Radius = radius;
            this.Color = color;
        }

        public double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override string ToString()
        {
            return $"Circle[ Radius: {Radius}, Color: {Color}, Area: {GetArea()} ]";
        }


    }
    public class Cylinder:Circle
    {
        public double Hight { get; set; }
        public Cylinder() 
        {
            this.Hight = 1.0;
        }

        public Cylinder(double radius, string color, double hight) : base(radius, color)
        {
            this.Hight = hight;
        }
        public double GetVolume()
        {
            return GetArea() * Hight;
        }
        public override string ToString()
        {
            return $"Cylinder[ Radius: {Radius}, Color: {Color}, Hight: {Hight}, Volume: {GetVolume()} ]";
        }


    }
    public class AppShape
    {
        public static void M1()
        {
            Circle c = new Circle();
            Console.WriteLine(c);
            Console.WriteLine("============================");
            Console.WriteLine();

            Circle c1 = new Circle(2.0, "blue");
            Console.WriteLine(c1);
            Console.WriteLine("============================");
            Console.WriteLine();

            Cylinder cy = new Cylinder();
            Console.WriteLine(cy);
            Console.WriteLine("============================");
            Console.WriteLine();

            Cylinder cy1 = new Cylinder(3.0, "green", 5.0);
            Console.WriteLine(cy1);
            Console.WriteLine("============================");
            Console.WriteLine();
        }
    }
}
