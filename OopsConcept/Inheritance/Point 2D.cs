using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Inheritance
{
  public class Point_2D
    {
        public float X { get; set; }
        public float Y { get; set; }

        public Point_2D() 
        {
            this.X = 0.0f;
            this.Y = 0.0f;
        }

        public Point_2D(float x, float y)
        {
            this.X = x;
            this.Y = y;
        }
        //
        public override string ToString()
        {
            return $"Point_2D[ X: {this.X}, Y: {this.Y} ]";
        }
    }
    public class Point_3D:Point_2D
    {
        public float Z { get; set; }
        public Point_3D() 
        {
            this.Z = 0.0f;
        }
        public Point_3D(float x, float y, float z) : base(x, y)
        {
            this.Z = z;
        }
        public override string ToString()
        {
            return $"Point_3D[ X: {this.X}, Y: {this.Y}, Z: {this.Z} ]";
        }



    }

    public class AppPoint 
    {
        public static void MainPoint() 
        { 
        }
    }
}
