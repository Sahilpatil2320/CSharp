using System;

// Abstract Parent Class
abstract class Shape
{
    // Abstract Method
    public abstract double CalculateArea();

    // Normal Method
    public void Display()
    {
        Console.WriteLine("Calculating shape area...");
    }
}

// Child Class 1
class Circle : Shape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * radius * radius;
    }
}

// Child Class 2
class Rectangle : Shape
{
    private double length;
    private double width;

    public Rectangle(double length, double width)
    {
        this.length = length;
        this.width = width;
    }

    public override double CalculateArea()
    {
        return length * width;
    }
}

// Main Class
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== CIRCLE =====");

        Shape circle = new Circle(5);

        circle.Display();

        Console.WriteLine($"Area: {circle.CalculateArea():F2}");

        Console.WriteLine("\n===== RECTANGLE =====");

        Shape rectangle = new Rectangle(10, 5);

        rectangle.Display();

        Console.WriteLine($"Area: {rectangle.CalculateArea():F2}");
    }
}