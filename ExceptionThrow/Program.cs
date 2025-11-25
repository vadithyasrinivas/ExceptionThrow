using System;

public class Age : Exception
{
    public Age(string message) : base(message)
    {
    }
}

class Program
{
    static void Main()
    {
        static void ValidateAge(int age)
        {
            if (age < 18)
            {
                throw new Age("Age must be 18 or above!");
            }
        }
        try
        {
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            ValidateAge(age);

            Console.WriteLine("Age accepted!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Custom Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Program ended safely.");
        }
    }
}
