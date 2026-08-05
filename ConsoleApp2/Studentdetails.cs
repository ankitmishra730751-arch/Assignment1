using System;

class Program1
{
    static void Main()
    {
        string name;
        int roll;
        float marks;

        Console.Write("Enter Name: ");
        name = Console.ReadLine();

        Console.Write("Enter Roll Number: ");
        roll = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Marks: ");
        marks = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine("\nStudent Details");
        Console.WriteLine("Name : " + name);
        Console.WriteLine("Roll Number : " + roll);
        Console.WriteLine("Marks : " + marks);
    }
}