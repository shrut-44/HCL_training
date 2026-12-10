using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"For loop: {i}");
        }

        int count = 1;

        while (count <= 5)
        {
            Console.WriteLine($"While loop: {count}");
            count++;
        }

        int number = 1;

        do
        {
            Console.WriteLine($"Do-while loop: {number}");
            number++;
        }
        while (number <= 3);

        int[] numbers = { 10, 20, 30, 40, 50 };

        Console.WriteLine($"Array length: {numbers.Length}");

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine(numbers[i]);
        }

        foreach (int item in numbers)
        {
            Console.WriteLine($"Item: {item}");
        }

        int total = 0;

        foreach (int item in numbers)
        {
            total += item;
        }

        Console.WriteLine($"Array sum: {total}");

        string message = "Hello CSharp";

        Console.WriteLine(message);
        Console.WriteLine($"Length: {message.Length}");
        Console.WriteLine($"Uppercase: {message.ToUpper()}");
        Console.WriteLine($"Lowercase: {message.ToLower()}");
        Console.WriteLine($"Contains CSharp: {message.Contains("CSharp")}");
        Console.WriteLine($"Substring: {message.Substring(0, 5)}");

        string[] names = { "Aarav", "Diya", "Kabir" };

        foreach (string person in names)
        {
            Console.WriteLine(person);
        }
    }
}
