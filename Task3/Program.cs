using System;

class Program
{
    static void Main()
    {
        ParameterDemo obj = new ParameterDemo();

        // ref example 
        int num = 10;
        obj.Increase(ref num);
        Console.WriteLine("After Increasing: " + num);

        // out example 
        string fullName;
        obj.GetFullName(out fullName);
        Console.WriteLine("Full Name: " + fullName);

        // params example 
        int total = obj.SumAll(5, 10, 15, 20, 25);
        Console.WriteLine("Sum of all numbers: " + total);
    }
}