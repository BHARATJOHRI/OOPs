using System;
namespace Everything_About_Technical
{
    abstract class Vehicle
    {
        public abstract void Start();  // No implementation
    }

    class Car : Vehicle
    {
        public override void Start()
        {
            Console.WriteLine("Car starts with key ignition.");
        }
    }

    class Abstraction
    {
        static void Main()
        {
            Vehicle myCar = new Car();
            myCar.Start();
        }
    }
}