using System;

class Program
{
    static void Main()
    {
        string name = "Aarav";
        int age = 21;
        double percentage = 87.5;
        bool isStudent = true;
        char grade = 'A';

        Console.WriteLine("Name: " + name);
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Percentage: {percentage}");
        Console.WriteLine($"Student: {isStudent}");
        Console.WriteLine($"Grade: {grade}");

        Console.Write("Enter your city: ");
        string city = Console.ReadLine();

        Console.Write("Enter two numbers: ");
        int first = int.Parse(Console.ReadLine());
        int second = int.Parse(Console.ReadLine());

        Console.WriteLine($"Sum: {first + second}");
        Console.WriteLine($"Difference: {first - second}");
        Console.WriteLine($"Product: {first * second}");

        if (second != 0)
        {
            Console.WriteLine($"Division: {(double)first / second}");
        }
        else
        {
            Console.WriteLine("Division by zero is not allowed.");
        }

        Console.WriteLine($"City: {city}");

        int marks = 76;

        if (marks >= 90)
        {
            Console.WriteLine("Grade: A");
        }
        else if (marks >= 75)
        {
            Console.WriteLine("Grade: B");
        }
        else if (marks >= 60)
        {
            Console.WriteLine("Grade: C");
        }
        else
        {
            Console.WriteLine("Grade: D");
        }

        switch (grade)
        {
            case 'A':
                Console.WriteLine("Excellent");
                break;
            case 'B':
                Console.WriteLine("Good");
                break;
            default:
                Console.WriteLine("Keep practicing");
                break;
        }
    }
}
