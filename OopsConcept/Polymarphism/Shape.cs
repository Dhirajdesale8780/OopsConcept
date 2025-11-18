using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Polymarphism
{
    public class Shape
    {
        public string Color {  get; set; }
        public bool Filled { get; set; }

        public Shape()
        {
            this.Color = "red";
            this.Filled = false;
            
        }
        public Shape(string color, bool filled)
        {
            this.Color= color;
            this.Filled = filled;
        }

        public virtual double GetArea()
        {
            return 0;
        }

        public override string ToString() {
            return $"Color: {Color}, Filled: {Filled}";
        
        }


    }
    public class Circle: Shape
    {
        public Shape Shape { get; set; }= new Shape();
        public double Radius { get; set; }
        

        public Circle(Shape shape, double radius)
        {
            Shape = shape;
            Radius = radius;
            
        }

        public Circle()
        {
            this.Shape = new Shape();
            this.Radius = 1.0;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override string ToString() {
            return $"{Shape} ,{Radius}, {GetArea()}";
        
        }


    }
    public class Rectangle: Shape
    {
        public Shape Shape { get; set; } = new Shape();
        public double Lenght { get; set; }
        public double Breadth { get; set; }

        public Rectangle()
        {
            this.Shape = new Shape();
            this.Lenght = 1.0;
            this.Breadth = 1.0;
            
        }
        public Rectangle(Shape shape, double length, double breadth )
        {
            this.Shape = shape;
            this.Lenght= length;
            this.Breadth= breadth;
            
        }
        public override double GetArea()
        {
            return Lenght * Breadth;    
        }
        public override string ToString() {
            return $"{Shape},lenghth is: {Lenght}, breadth is: {Breadth},Area is: {GetArea()}";
        
        }
    }
    public class DataShape
    {
        public static void M2()
        {
            Shape s1 = new Circle();
            Console.WriteLine(s1);

           Shape s2 = new Shape("blue", true);
            Shape s3= new Circle(s2, 2.5);
            Console.WriteLine(s3);


        }

    }
}
