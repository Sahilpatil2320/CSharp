using System;

class Program
{
    // 1. Method Overloading by Number of Parameters

    static int Add(int a, int b)
    {
        return a + b;
    }

    static int Add(int a, int b, int c)
    {
        return a + b + c;
    }


    // 2. Method Overloading by Parameter Data Types

    static int Multiply(int a, int b)
    {
        return a * b;
    }

    static double Multiply(double a, double b)
    {
        return a * b;
    }


    // 3. Method Overloading by Parameter Order

    static void Display(int number, string name)
    {
        Console.WriteLine($"Number: {number}, Name: {name}");
    }

    static void Display(string name, int number)
    {
        Console.WriteLine($"Name: {name}, Number: {number}");
    }


    // 4. Multiple Overloaded Calculate Methods

    static int Calculate(int a, int b)
    {
        return a + b;
    }

    static int Calculate(int a, int b, int c)
    {
        return a + b + c;
    }

    static double Calculate(double a, double b)
    {
        return a + b;
    }


    // Main Method

    static void Main(string[] args)
    {
        Console.WriteLine("===== ADDITION =====");

        Console.WriteLine(Add(10, 20));
        Console.WriteLine(Add(10, 20, 30));


        Console.WriteLine("\n===== MULTIPLICATION =====");

        Console.WriteLine(Multiply(5, 4));
        Console.WriteLine(Multiply(5.5, 2.5));


        Console.WriteLine("\n===== DISPLAY =====");

        Display(101, "Sahil");
        Display("Sahil", 101);


        Console.WriteLine("\n===== CALCULATE =====");

        Console.WriteLine(Calculate(10, 20));
        Console.WriteLine(Calculate(10, 20, 30));
        Console.WriteLine(Calculate(10.5, 20.5));
    }
}