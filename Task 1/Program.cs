using System;

class Program
{
    static void Main()
    {
        // Create first object
        Student s1 = new Student();
        s1.name = "Rohan";
        s1.age = 21;
        s1.faculty = "BSc. Hons Computing";

        // Create second object
        Student s2 = new Student();
        s2.name = "Sohail";
        s2.age = 29;
        s2.faculty = "Management";

        // Display object 1 details
        Console.WriteLine("Student 1 Details:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Faculty: " + s1.faculty);

        Console.WriteLine();

        // Display object 2 details
        Console.WriteLine("Student 2 Details:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Faculty: " + s2.faculty);

        Console.WriteLine();

        // Print static field
        Console.WriteLine("College Name: " + Student.collegeName);
    }
}