using System;

class Program
{
    static void Main()
    {
        // Object using default constructor
        Player p1 = new Player();
        p1.playerName = "Sohail";
        p1.level = 1;
        p1.health = 100;
        Console.WriteLine("Player 1 Details:");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);

        Console.WriteLine();

        // Object using parameterized constructor
        Player p2 = new Player("Rohan", 5, 100);
        Console.WriteLine("Player 2 Details:");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);
    }
}