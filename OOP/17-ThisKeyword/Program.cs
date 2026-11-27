using System;

class Student
{
    // Fields
    public string name;
    public int age;
    public double cgpa;

    // 1. Using this to distinguish fields and parameters
    public Student(string name, int age, double cgpa)
    {
        this.name = name;
        this.age = age;
        this.cgpa = cgpa;
    }

    // 2. Using this to call another method
    public void DisplayDetails()
    {
        Console.WriteLine("Name: " + this.name);
        Console.WriteLine("Age: " + this.age);
        Console.WriteLine("CGPA: " + this.cgpa);
    }

    // 3. Using this for constructor chaining
    public Student() : this("Unknown", 0, 0.0)
    {
        Console.WriteLine("Default Constructor Called");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Object using parameterized constructor
        Console.WriteLine("===== STUDENT 1 =====");

        Student student1 = new Student("Sahil", 21, 8.02);

        student1.DisplayDetails();


        // Object using default constructor
        Console.WriteLine("\n===== STUDENT 2 =====");

        Student student2 = new Student();

        student2.DisplayDetails();
    }
}