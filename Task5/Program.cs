using System;

class Program
{
    static void Main()
    {
        // --- Task 1: Sum from 1 to N using for loop ---
        Console.Write("Enter a number N: ");
        int N = Convert.ToInt32(Console.ReadLine());
        int sum = 0;

        for (int i = 1; i <= N; i++)
        {
            sum += i;
        }
        Console.WriteLine("Sum from 1 to " + N + " = " + sum);


        // --- Task 2: Print numbers 1–20 using while loop ---
        Console.WriteLine("\nNumbers from 1 to 20 (skip multiples of 4, stop at 15):");
        int num = 1;
        while (num <= 20)
        {
            if (num % 4 == 0)
            {
                num++;
                continue;
            }

            if (num == 15)
                break;

            Console.WriteLine(num);
            num++;
        }


        // --- Task 3: Sum of all elements in an array using foreach loop ---
        int[] numbers = { 5, 10, 15, 20, 25 };
        int total = 0;

        foreach (int value in numbers)
        {
            total += value;
        }

        Console.WriteLine("\nSum of array elements = " + total);
    }
}
