using System;

class Student
{
    public string name;
    public int age;
    public double cgpa;

    // 1. Default Constructor
    public Student()
    {
        name = "Unknown";
        age = 0;
        cgpa = 0.0;

        Console.WriteLine("Default Constructor Called");
    }

    // 2. Parameterized Constructor
    public Student(string studentName, int studentAge, double studentCgpa)
    {
        name = studentName;
        age = studentAge;
        cgpa = studentCgpa;

        Console.WriteLine("Parameterized Constructor Called");
    }

    // 3. Display Method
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
        // Object using Default Constructor
        Console.WriteLine("===== STUDENT 1 =====");

        Student student1 = new Student();

        student1.DisplayDetails();


        // Object using Parameterized Constructor
        Console.WriteLine("\n===== STUDENT 2 =====");

        Student student2 = new Student("Sahil", 21, 8.02);

        student2.DisplayDetails();


        // Another object using Parameterized Constructor
        Console.WriteLine("\n===== STUDENT 3 =====");

        Student student3 = new Student("Rahul", 22, 8.5);

        student3.DisplayDetails();
    }
}