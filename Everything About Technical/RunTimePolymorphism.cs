using System;
namespace Everything_About_Technical
{
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Animal makes sound");
        }
    }

    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Dog barks");
        }
    }

    class RunTimePolymorphism
    {
        static void Main()
        {
            Animal animal = new Dog();  // Parent reference, child object
            animal.MakeSound();         // Calls Dog's method
        }
    }
}