// C# Methods

// 1. Method without Parameters and Return Value

Console.WriteLine("===== METHOD WITHOUT PARAMETERS =====");

static void Greet()
{
    Console.WriteLine("Welcome to C# Programming!");
}

Greet();


// 2. Method with Parameters

Console.WriteLine("\n===== METHOD WITH PARAMETERS =====");

static void DisplayStudent(string name, int age)
{
    Console.WriteLine("Name: " + name);
    Console.WriteLine("Age: " + age);
}

DisplayStudent("Sahil", 21);


// 3. Method with Return Value

Console.WriteLine("\n===== METHOD WITH RETURN VALUE =====");

static int GetNumber()
{
    return 100;
}

int number = GetNumber();

Console.WriteLine("Returned Number: " + number);


// 4. Method with Parameters and Return Value

Console.WriteLine("\n===== METHOD WITH PARAMETERS AND RETURN =====");

static int Add(int a, int b)
{
    return a + b;
}

int result = Add(10, 20);

Console.WriteLine("Addition: " + result);


// 5. Method with Multiple Parameters

Console.WriteLine("\n===== MULTIPLE PARAMETERS =====");

static double CalculateAverage(int a, int b, int c)
{
    return (a + b + c) / 3.0;
}

double average = CalculateAverage(80, 90, 85);

Console.WriteLine("Average: " + average);


// 6. Method with Conditional Logic

Console.WriteLine("\n===== EVEN OR ODD =====");

static bool IsEven(int number)
{
    return number % 2 == 0;
}

Console.WriteLine(IsEven(10));
Console.WriteLine(IsEven(7));


// 7. Method Returning String

Console.WriteLine("\n===== STRING RETURN METHOD =====");

static string GetGrade(int marks)
{
    if (marks >= 90)
    {
        return "A";
    }
    else if (marks >= 75)
    {
        return "B";
    }
    else if (marks >= 60)
    {
        return "C";
    }
    else
    {
        return "D";
    }
}

Console.WriteLine("Grade: " + GetGrade(85));


// 8. Expression-Bodied Method

Console.WriteLine("\n===== EXPRESSION-BODIED METHOD =====");

static int Square(int number) => number * number;

Console.WriteLine("Square: " + Square(5));


Console.WriteLine("\n==============================");