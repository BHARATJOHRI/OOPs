using System;
namespace Everything_About_Technical
{
    class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating.");
        }
    }

    class Dog : Animal
    {
        public void Bark()
        {
            Console.WriteLine("Dog is barking.");
        }
    }

    class Inheritance
    {
        static void Main()
        {
            Dog dog = new Dog();

            dog.Eat();   // Inherited method
            dog.Bark();  // Own method
        }
    }
}