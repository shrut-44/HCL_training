using System;

class Customer
{
    public string Name { get; set; }
    public string Id { get; set; }
    public string City { get; set; }

    public Customer(string name, string id, string city)
    {
        Name = name;
        Id = id;
        City = city;
    }
}

abstract class BankAccount
{
    private Customer _customer;

    public string AccountNo { get; set; }
    public double AccountBalance { get; set; }

    public void DisplayData()
    {
        if (_customer == null)
        {
            Console.WriteLine("Please input customer data first.");
            return;
        }

        Console.WriteLine($"Customer Name : {_customer.Name}");
        Console.WriteLine($"Customer ID : {_customer.Id}");
        Console.WriteLine($"Customer City : {_customer.City}");
        Console.WriteLine($"Customer AccountNo : {AccountNo}");
        Console.WriteLine($"Customer AccountBalance : {AccountBalance}");
    }

    public void InputData(string name, string id, string city, string accountNo)
    {
        _customer = new Customer(name, id, city);
        AccountNo = accountNo;
    }

    public abstract void Deposit(double amount);
    public abstract void Withdraw(double amount);
    public abstract double CalculateInterest();
}

class SavingsAccount : BankAccount
{
    public override void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid amount");
            return;
        }

        if (AccountBalance >= amount + 1000)
        {
            AccountBalance -= amount;
        }
        else
        {
            Console.WriteLine("Insufficient Balance");
        }
    }

    public override void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid amount");
            return;
        }

        AccountBalance += amount;
    }

    public override double CalculateInterest()
    {
        return AccountBalance * 0.04;
    }
}

class CurrentAccount : BankAccount
{
    public override void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid amount");
            return;
        }

        AccountBalance += amount;
    }

    public override void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid amount");
            return;
        }

        if (AccountBalance >= amount)
        {
            AccountBalance -= amount;
        }
        else
        {
            Console.WriteLine("Insufficient Balance");
        }
    }

    public override double CalculateInterest()
    {
        return AccountBalance * 0.02;
    }
}

class Program
{
    public static void Main()
    {
        BankAccount bk;

        Console.WriteLine("Select your account type");
        Console.WriteLine("1. Savings Account\n2. Current Account");
        Console.Write("Enter your choice : ");

        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            bk = new SavingsAccount();
        }
        else if (choice == 2)
        {
            bk = new CurrentAccount();
        }
        else
        {
            Console.WriteLine("Invalid account type");
            return;
        }

        int flag = 1;

        while (flag == 1)
        {
            Console.WriteLine("\n1. Input Data\n2. Display Data\n3. Deposit\n4. Withdraw\n5. Interest\n6. Exit");
            Console.Write("Enter your choice number : ");

            int ch = int.Parse(Console.ReadLine());

            switch (ch)
            {
                case 1:
                    Console.Write("Enter your Name : ");
                    string name = Console.ReadLine();

                    Console.Write("Enter your Id : ");
                    string id = Console.ReadLine();

                    Console.Write("Enter your City : ");
                    string city = Console.ReadLine();

                    Console.Write("Enter your Account Number : ");
                    string accountNo = Console.ReadLine();

                    bk.InputData(name, id, city, accountNo);
                    break;

                case 2:
                    bk.DisplayData();
                    break;

                case 3:
                    Console.Write("Enter amount : ");
                    double depositAmount = double.Parse(Console.ReadLine());
                    bk.Deposit(depositAmount);
                    break;

                case 4:
                    Console.Write("Enter amount : ");
                    double withdrawAmount = double.Parse(Console.ReadLine());
                    bk.Withdraw(withdrawAmount);
                    break;

                case 5:
                    Console.WriteLine($"Interest is : {bk.CalculateInterest()}");
                    break;

                case 6:
                    flag = 0;
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}
