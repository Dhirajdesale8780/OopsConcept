using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsConcept.Abstraction
{
  public abstract class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public abstract void MakeSound();
        protected Animal()
        {
            this.Name = "Unknown";  
            this.Age = 0;
        }
        protected Animal(string name, int age)
        {
            this.Name = name;
            this.Age = age;

        }
    }
     public class Dog: Animal
    {
        public Dog(string name, int age)
        {
            this.Name = name;
            this.Age = age;
        }

        public Dog()
        {
            this.Name = "Tommy";
            this.Age = 10;
        }
        public override void MakeSound()
        {
            Console.WriteLine("bark");
        }

        public override string ToString()
        {
            return $"Dog Name: {Name}, Age: {Age},";
        }

    }

    class Cat: Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }
    public class AppAnimal
    {
        public static void MainAnimal()
        {
            Animal d1 = new Dog();
            d1.MakeSound();
            Console.WriteLine(d1);
            Animal d2 = new Dog("Rex", 5);
            d2.MakeSound();
            Console.WriteLine(d2);
            Animal c1 = new Cat();
            c1.MakeSound();
            Console.WriteLine(c1);


        }

    }
    

}
