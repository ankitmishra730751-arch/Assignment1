using System;

class Program8
{
    static void Main()
    {
        int n;
        long fact = 1;

        Console.Write("Enter Number: ");
        n = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            fact = fact * i;
        }

        Console.WriteLine("Factorial = " + fact);
    }
}
