using System;

public class ParameterDemo
{
    // Method 1: Increase number by 10 using ref
    public void Increase(ref int number)
    {
        number += 10;
    }

    // Method 2: Assign full name using out parameter
    public void GetFullName(out string fullname)
    {
        fullname = "Rohan Rai";   // assign value to out variable
    }

    // Method 3: Return sum of all numbers using params
    public int SumAll(params int[] numbers)
    {
        int sum = 0;

        foreach (int n in numbers)
        {
            sum += n;
        }

        return sum;
    }
}