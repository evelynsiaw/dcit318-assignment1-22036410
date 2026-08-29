using System;

namespace TriangleTypeIdentifier
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Triangle Type Identifier ===");

            double sideA = ReadSide("Side A");
            double sideB = ReadSide("Side B");
            double sideC = ReadSide("Side C");

            if (sideA <= 0 || sideB <= 0 || sideC <= 0)
            {
                Console.WriteLine("Error: All sides must be greater than 0.");
            }
            else if (!IsValidTriangle(sideA, sideB, sideC))
            {
                Console.WriteLine("Error: These lengths do not form a valid triangle.");
            }
            else
            {
                string triangleType = GetTriangleType(sideA, sideB, sideC);
                Console.WriteLine($"\nSides: {sideA}, {sideB}, {sideC}");
                Console.WriteLine($"Triangle Type: {triangleType}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static double ReadSide(string label)
        {
            double value;
            while (true)
            {
                Console.Write($"Enter length of {label}: ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out value))
                    return value;

                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }

        static bool IsValidTriangle(double a, double b, double c)
        {
            // Triangle inequality theorem: sum of any two sides must exceed the third
            return (a + b > c) && (a + c > b) && (b + c > a);
        }

        static string GetTriangleType(double a, double b, double c)
        {
            if (a == b && b == c)
                return "Equilateral";
            else if (a == b || b == c || a == c)
                return "Isosceles";
            else
                return "Scalene";
        }
    }
}
