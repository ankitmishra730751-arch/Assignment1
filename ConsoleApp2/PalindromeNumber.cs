using System;

class Program10
{
    static void Main()
    {
        int num, temp, rev = 0;

        Console.Write("Enter Number: ");
        num = Convert.ToInt32(Console.ReadLine());

        temp = num;

        while (temp > 0)
        {
            rev = rev * 10 + temp % 10;
            temp = temp / 10;
        }

        if (num == rev)
            Console.WriteLine("Palindrome");
        else
            Console.WriteLine("Not Palindrome");
    }
}
