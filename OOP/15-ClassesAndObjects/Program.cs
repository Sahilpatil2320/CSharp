using System;

class Student
{
    // Fields
    public string name;
    public int age;
    public double cgpa;

    // Method
    public void DisplayDetails()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("CGPA: " + cgpa);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Creating first object
        Student student1 = new Student();

        student1.name = "Sahil";
        student1.age = 21;
        student1.cgpa = 8.02;

        // Creating second object
        Student student2 = new Student();

        student2.name = "Rahul";
        student2.age = 22;
        student2.cgpa = 8.5;

        // Calling methods using objects
        Console.WriteLine("===== STUDENT 1 =====");
        student1.DisplayDetails();

        Console.WriteLine("\n===== STUDENT 2 =====");
        student2.DisplayDetails();
    }
}