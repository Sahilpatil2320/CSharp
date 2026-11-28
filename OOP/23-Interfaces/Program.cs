using System;

// Interface
interface IPayment
{
    void ProcessPayment(double amount);
}

// First Implementation
class UPIPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"UPI Payment: Rs. {amount}");
    }
}

// Second Implementation
class CardPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Card Payment: Rs. {amount}");
    }
}

// Multiple Interface Example
interface INotification
{
    void SendNotification();
}

class OnlinePayment : IPayment, INotification
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Online Payment: Rs. {amount}");
    }

    public void SendNotification()
    {
        Console.WriteLine("Payment notification sent.");
    }
}

// Main Class
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== UPI PAYMENT =====");

        IPayment upi = new UPIPayment();
        upi.ProcessPayment(1000);

        Console.WriteLine("\n===== CARD PAYMENT =====");

        IPayment card = new CardPayment();
        card.ProcessPayment(2000);

        Console.WriteLine("\n===== ONLINE PAYMENT =====");

        OnlinePayment online = new OnlinePayment();
        online.ProcessPayment(3000);
        online.SendNotification();
    }
}