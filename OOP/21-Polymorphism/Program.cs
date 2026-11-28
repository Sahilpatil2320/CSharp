using System;

class Calculator
{
    // Compile-Time Polymorphism

    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }
}


// Parent Class
class Animal
{
    // Runtime Polymorphism

    public virtual void Sound()
    {
        Console.WriteLine("Animal makes a sound.");
    }
}


// Child Class 1
class Dog : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Dog barks.");
    }
}


// Child Class 2
class Cat : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Cat meows.");
    }
}


// Program Class
class Program
{
    static void Main(string[] args)
    {
        // 1. Compile-Time Polymorphism

        Console.WriteLine("===== COMPILE-TIME POLYMORPHISM =====");

        Calculator calculator = new Calculator();

        Console.WriteLine(calculator.Add(10, 20));

        Console.WriteLine(calculator.Add(10, 20, 30));

        Console.WriteLine(calculator.Add(10.5, 20.5));


        // 2. Runtime Polymorphism

        Console.WriteLine("\n===== RUNTIME POLYMORPHISM =====");

        Animal animal1 = new Dog();

        Animal animal2 = new Cat();

        animal1.Sound();

        animal2.Sound();
    }
}