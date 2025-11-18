using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Abstraction.Interface
{
    public interface IVehicle
    {
        public void Start();
        public void Stop();


    }
    public class Car: IVehicle
    {
        public void Start()
        {
            Console.WriteLine("Car is Start");

        }
        public void Stop()
        {
            Console.WriteLine("Car is stop");
        }
        
    }  
    public class Bike: IVehicle
    {
        public void Start()
        {
            Console.WriteLine("Bike is Start");

        }
        public void Stop()
        {
            Console.WriteLine("Bike is stop");
        }
    }

    public class AppVehicle
    {
        public static void MainVehicle()
        {
           IVehicle vehicle = new Car();
           vehicle.Stop();
            Console.WriteLine(vehicle);
        }

    }
}
