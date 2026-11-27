using System;

// Parent Class
class Animal
{
    public virtual void Sound()
    {
        Console.WriteLine("Animal makes a sound.");
    }

    public void Eat()
    {
        Console.WriteLine("Animal is eating.");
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

// Child Class 3
class Cow : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Cow moos.");
    }
}

// Program Class
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== DOG =====");

        Dog dog = new Dog();

        dog.Sound();
        dog.Eat();


        Console.WriteLine("\n===== CAT =====");

        Cat cat = new Cat();

        cat.Sound();
        cat.Eat();


        Console.WriteLine("\n===== COW =====");

        Cow cow = new Cow();

        cow.Sound();
        cow.Eat();
    }
}