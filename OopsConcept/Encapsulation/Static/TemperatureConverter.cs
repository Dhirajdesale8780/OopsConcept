using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Encapsulation.Static
{
    public static class TemperatureConverter
    {
        public static double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }
     


    }
    class TempData 
    {
        public static void M1()
        {
            
            
            Console.WriteLine("Cesius to F is ="+TemperatureConverter.CelsiusToFahrenheit(23));
            Console.WriteLine("Fahrenheit is C is =" +TemperatureConverter.FahrenheitToCelsius(37));


        }
    
    }


}
