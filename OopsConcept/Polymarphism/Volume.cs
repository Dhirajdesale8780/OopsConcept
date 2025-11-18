using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Polymarphism
{
    public class Volume
    {
        public int Calculate(int side)
        {
            return side * side * side;
        }

        public double Calculate(double radius, double height)
        {
            return Math.PI * radius * radius * height;
        }

        public double Calculate(double length, double breadth, double height)
        {
            return length * breadth * height;
        }
        public class AppVolume
        {
            public static void Show()
            {
                Volume volume = new Volume();
                int cubeVolume = volume.Calculate(3);
                Console.WriteLine("Volume of Cube: " + cubeVolume);
                Console.WriteLine("=============================================================");
                Console.WriteLine();

                double cylinderVolume = volume.Calculate(2.5, 7.0);
                Console.WriteLine("Volume of Cylinder: " + cylinderVolume);
                Console.WriteLine("=============================================================");
                Console.WriteLine();

                double boxVolume = volume.Calculate(4.0, 5.0, 6.0);
                Console.WriteLine("Volume of Box: " + boxVolume);
                Console.WriteLine("=============================================================");

            }

        }


    }
}

