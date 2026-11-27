using System;

class BankAccount
{
    // Private field
    private double balance;

    // Constructor
    public BankAccount(double initialBalance)
    {
        if (initialBalance >= 0)
        {
            balance = initialBalance;
        }
        else
        {
            balance = 0;
        }
    }

    // Deposit method
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Amount deposited successfully.");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

    // Withdraw method
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid withdrawal amount.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else
        {
            balance -= amount;
            Console.WriteLine("Amount withdrawn successfully.");
        }
    }

    // Getter method
    public double GetBalance()
    {
        return balance;
    }
}

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount(10000);

        Console.WriteLine("Initial Balance: " + account.GetBalance());

        Console.WriteLine("\n===== DEPOSIT =====");

        account.Deposit(2000);

        Console.WriteLine("Current Balance: " + account.GetBalance());

        Console.WriteLine("\n===== WITHDRAW =====");

        account.Withdraw(3000);

        Console.WriteLine("Current Balance: " + account.GetBalance());

        Console.WriteLine("\n===== INVALID WITHDRAWAL =====");

        account.Withdraw(15000);

        Console.WriteLine("Final Balance: " + account.GetBalance());
    }
}