using System;

class Program
{
    static void Main()
    {
        // DAY TYPE LOGIC 
        Console.Write("Enter a day: ");
        string day = Console.ReadLine().Trim().ToLower();

        DayType type;

        if (day == "friday" || day == "saturday")
            type = DayType.Weekend;
        else
            type = DayType.Weekday;

        Console.WriteLine("It is: " + type);
        Console.WriteLine();


        // BOOK RECORD LOGIC 
        // First book object
        Book book1 = new Book("C# Basics", "Rohan Rai", 499.99);

        // Second book using 'with' expression (changing title & price)
        Book book2 = book1 with { title = "Artificial Intelligenc", price = 799.99 };

        // Print first object
        Console.WriteLine("Book 1:");
        Console.WriteLine($"Title: {book1.title}, Author: {book1.author}, Price: {book1.price}");

        Console.WriteLine();

        // Deconstruct second object
        var (t, a, p) = book2;

        Console.WriteLine("Book 2:");
        Console.WriteLine("Title: " + t);
        Console.WriteLine("Author: " + a);
        Console.WriteLine("Price: " + p);
    }
}