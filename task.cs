using System;

class Account
{
    public string title;
    public int accountNumber;
    public double balance;

    public Account(string t, int n, double b)
    {
        title = t;
        accountNumber = n;
        balance = b;
    }

    public void Display()
    {
        Console.WriteLine("Name: " + title);
        Console.WriteLine("Account Number: " + accountNumber);
        Console.WriteLine("Balance: " + balance);
    }
}

class StudentAccount : Account
{
    public StudentAccount(string t, int n, double b)
        : base(t, n, b)
    {
    }

    public void Credit(double amount)
    {
        if (amount > 0 && balance + amount <= 500000)
        {
            balance = balance + amount;
            Console.WriteLine("Deposit successful");
        }
        else
        {
            Console.WriteLine("Deposit blocked! Limit is 500000");
        }
    }

    public void Debit(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance = balance - amount;
            Console.WriteLine("Withdrawal successful");
        }
        else
        {
            Console.WriteLine("Withdrawal blocked!");
        }
    }

    public void Profit()
    {
        double profit = balance * 0.05;
        double tax = profit * 0.02;

        balance = balance + profit - tax;

        Console.WriteLine("Profit: " + profit);
        Console.WriteLine("Tax: " + tax);
    }
}

class SalaryAccount : Account
{
    public SalaryAccount(string t, int n, double b)
        : base(t, n, b)
    {
    }

    public void Credit(double amount)
    {
        if (amount > 0)
        {
            balance = balance + amount;
            Console.WriteLine("Deposit successful");
        }
        else
        {
            Console.WriteLine("Invalid amount");
        }
    }

    public void Debit(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance = balance - amount;
            Console.WriteLine("Withdrawal successful");
        }
        else
        {
            Console.WriteLine("Withdrawal blocked!");
        }
    }

    public void Profit()
    {
        double profit = balance * 0.02;
        double tax = profit * 0.05;

        balance = balance + profit - tax;

        Console.WriteLine("Profit: " + profit);
        Console.WriteLine("Tax: " + tax);
    }
}

class Program
{
    static void Main()
    {
        StudentAccount s1 =
            new StudentAccount("Hifza", 101, 100000);

        Console.WriteLine("STUDENT ACCOUNT");

        s1.Display();
        s1.Credit(50000);
        s1.Debit(20000);
        s1.Credit(400000);
        s1.Profit();
        s1.Display();


        SalaryAccount s2 =
            new SalaryAccount("Ali", 102, 80000);

        Console.WriteLine("\nSALARY ACCOUNT");

        s2.Display();
        s2.Credit(20000);
        s2.Debit(10000);
        s2.Debit(200000);
        s2.Profit();
        s2.Display();
    }
}