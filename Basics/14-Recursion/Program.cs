using System;

class Program
{
    // 1. Countdown using Recursion

    static void CountDown(int number)
    {
        if (number == 0)
        {
            Console.WriteLine("Done!");
            return;
        }

        Console.WriteLine(number);

        CountDown(number - 1);
    }


    // 2. Factorial using Recursion

    static int Factorial(int number)
    {
        if (number == 0 || number == 1)
        {
            return 1;
        }

        return number * Factorial(number - 1);
    }


    // 3. Sum of Numbers using Recursion

    static int SumNumbers(int number)
    {
        if (number == 0)
        {
            return 0;
        }

        return number + SumNumbers(number - 1);
    }


    // 4. Fibonacci using Recursion

    static int Fibonacci(int number)
    {
        if (number <= 1)
        {
            return number;
        }

        return Fibonacci(number - 1) + Fibonacci(number - 2);
    }


    // 5. Power of a Number using Recursion

    static int Power(int number, int exponent)
    {
        if (exponent == 0)
        {
            return 1;
        }

        return number * Power(number, exponent - 1);
    }


    // Main Method

    static void Main(string[] args)
    {
        Console.WriteLine("===== COUNTDOWN =====");

        CountDown(5);


        Console.WriteLine("\n===== FACTORIAL =====");

        Console.WriteLine("Factorial of 5: " + Factorial(5));


        Console.WriteLine("\n===== SUM OF NUMBERS =====");

        Console.WriteLine("Sum from 1 to 5: " + SumNumbers(5));


        Console.WriteLine("\n===== FIBONACCI =====");

        for (int i = 0; i < 7; i++)
        {
            Console.Write(Fibonacci(i) + " ");
        }


        Console.WriteLine("\n\n===== POWER =====");

        Console.WriteLine("2 raised to 4: " + Power(2, 4));
    }
}