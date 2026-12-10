using System;

class Calculator
{
    public int Add(int first, int second)
    {
        return first + second;
    }

    public double Add(double first, double second)
    {
        return first + second;
    }

    public void DisplayMessage(string message)
    {
        Console.WriteLine(message);
    }

    public int Multiply(int first, int second = 2)
    {
        return first * second;
    }

    public void UpdateValue(ref int value)
    {
        value += 10;
    }

    public void CreateValue(out int value)
    {
        value = 100;
    }
}

class Program
{
    static int Square(int number)
    {
        return number * number;
    }

    static void PrintNumbers(params int[] numbers)
    {
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }

    static void Main()
    {
        Calculator calculator = new Calculator();

        int sum = calculator.Add(10, 20);
        double decimalSum = calculator.Add(2.5, 3.5);

        Console.WriteLine($"Integer sum: {sum}");
        Console.WriteLine($"Decimal sum: {decimalSum}");

        calculator.DisplayMessage("Methods in C#");
        Console.WriteLine($"Multiply: {calculator.Multiply(5)}");
        Console.WriteLine($"Multiply: {calculator.Multiply(5, 4)}");

        int value = 5;
        calculator.UpdateValue(ref value);
        Console.WriteLine($"Ref value: {value}");

        int result;
        calculator.CreateValue(out result);
        Console.WriteLine($"Out value: {result}");

        Console.WriteLine($"Square: {Square(6)}");

        PrintNumbers(1, 2, 3, 4, 5);
    }
}
