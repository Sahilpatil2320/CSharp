using System;

// Parent Class
class Animal
{
    public string name;

    public void Eat()
    {
        Console.WriteLine(name + " is eating.");
    }

    public void Sleep()
    {
        Console.WriteLine(name + " is sleeping.");
    }
}

// Child Class
class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine(name + " is barking.");
    }
}

// Another Child Class
class Cat : Animal
{
    public void Meow()
    {
        Console.WriteLine(name + " is meowing.");
    }
}

// Program Class
class Program
{
    static void Main(string[] args)
    {
        // Dog Object
        Console.WriteLine("===== DOG =====");

        Dog dog = new Dog();

        dog.name = "Tommy";

        dog.Eat();
        dog.Sleep();
        dog.Bark();


        // Cat Object
        Console.WriteLine("\n===== CAT =====");

        Cat cat = new Cat();

        cat.name = "Kitty";

        cat.Eat();
        cat.Sleep();
        cat.Meow();
    }
}