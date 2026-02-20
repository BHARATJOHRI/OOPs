using System;
namespace Everything_About_Technical
{
    class Calculator
    {
        // Method 1
        public int Add(int a, int b)
        {
            return a + b;
        }

        // Method 2
        public double Add(double a, double b)
        {
            return a + b;
        }
    }

    class CompileTimePolymorphism
    {
        static void Main()
        {
            Calculator calc = new Calculator();

            Console.WriteLine(calc.Add(5, 10));        // Calls int version
            Console.WriteLine(calc.Add(5.5, 2.5));    // Calls double version
        }
    }
}