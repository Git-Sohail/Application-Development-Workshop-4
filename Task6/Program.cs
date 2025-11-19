using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter marks: ");
        int.TryParse(Console.ReadLine(), out int marks);

        Console.Write("Enter total: ");
        int.TryParse(Console.ReadLine(), out int total);

        // DEBUGGING NOTE 
        // BREAKPOINT 1:
        // At this point, when debugging, we can see that both marks and total
        // are integers. When marks / total is calculated, C# performs INTEGER DIVISION.
        // Integer division removes decimal values, so something like 45 / 50 becomes 0.
        // This is the reason the final percentage becomes incorrect.

        double percentage = (double)marks / total * 100;


        // DEBUGGING NOTE 
        // BREAKPOINT 2:
        // Inspecting 'percentage' here shows it is 0 or some wrong value.
        // This confirms the issue is caused by integer division.
        //
        // HOW TO FIX:
        // Convert one of the values to double:
        // double percentage = (double)marks / total * 100;
        // This forces floating-point division and produces the correct output.


        Console.WriteLine("Percentage = " + percentage);
    }
}