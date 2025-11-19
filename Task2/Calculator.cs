using System;

public class Calculator
{
    // Method 1: Prints welcome message
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    // Method 2: Adds two numbers
    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    // Method 3: Multiplies two numbers (num2 is optional)
    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}