using System;

namespace TicketPriceCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Movie Ticket Price Calculator ===");
            Console.Write("Enter your age: ");

            string input = Console.ReadLine();

            if (int.TryParse(input, out int age))
            {
                if (age < 0)
                {
                    Console.WriteLine("Error: Age cannot be negative.");
                }
                else
                {
                    decimal price = GetTicketPrice(age);
                    string category = GetCategory(age);

                    Console.WriteLine($"\nAge: {age}");
                    Console.WriteLine($"Category: {category}");
                    Console.WriteLine($"Ticket Price: GHC{price}");
                }
            }
            else
            {
                Console.WriteLine("Error: Please enter a valid whole number for age.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static decimal GetTicketPrice(int age)
        {
            if (age <= 12 || age >= 65)
                return 7.00m;
            else
                return 10.00m;
        }

        static string GetCategory(int age)
        {
            if (age <= 12)
                return "Child";
            else if (age >= 65)
                return "Senior Citizen";
            else
                return "Regular";
        }
    }
}
