using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter a number: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Invalid number format");
            }
            else
            {
                int number = Convert.ToInt32(input);
                Console.WriteLine("You entered: " + number);
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid number format");
        }
        finally
        {
            Console.WriteLine("Program Executed");
        }

    
        Console.Write("\nEnter your password: ");
        string? password = Console.ReadLine();

        try
        {
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                throw new Exception("Password must be at least 6 characters.");
            }

            Console.WriteLine("Password satisfied the requirement");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
