using System;

class Program
{
    static void Main()
    {
        // Create object
        Calculator calc = new Calculator();

        // Call the welcome method
        calc.PrintWelcome();

        // Call Add
        int sum = calc.Add(5, 5);
        Console.WriteLine("Addition: " + sum);

        // Call Multiply (both parameters)
        int mul1 = calc.Multiply(4, 3);
        Console.WriteLine("Multiplication (4 * 3): " + mul1);

        // Call Multiply (using default parameter)
        int mul2 = calc.Multiply(8);
        Console.WriteLine("Multiplication using default value (8 * 1): " + mul2);
    }
}