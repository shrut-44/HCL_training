using System;
using System.Collections.Generic;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void Display()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}

class Student : Person
{
    public string Course { get; set; }

    public Student(string name, int age, string course) : base(name, age)
    {
        Course = course;
    }

    public override void Display()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Course: {Course}");
    }
}

abstract class Shape
{
    public abstract double CalculateArea();

    public void Show()
    {
        Console.WriteLine($"Area: {CalculateArea()}");
    }
}

class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

class Program
{
    static void Main()
    {
        Person person = new Person("Aarav", 21);
        person.Display();

        Student student = new Student("Diya", 20, "CSE");
        student.Display();

        Person polymorphicPerson = new Student("Kabir", 22, "AIML");
        polymorphicPerson.Display();

        Shape shape = new Circle(5);
        shape.Show();

        List<string> names = new List<string>();
        names.Add("Aarav");
        names.Add("Diya");
        names.Add("Kabir");

        foreach (string name in names)
        {
            Console.WriteLine(name);
        }

        Dictionary<int, string> students = new Dictionary<int, string>();
        students.Add(101, "Aarav");
        students.Add(102, "Diya");

        if (students.TryGetValue(101, out string studentName))
        {
            Console.WriteLine(studentName);
        }

        HashSet<int> uniqueNumbers = new HashSet<int> { 1, 2, 2, 3, 4 };

        foreach (int number in uniqueNumbers)
        {
            Console.WriteLine(number);
        }
    }
}
