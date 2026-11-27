// C# Conditional Statements

// 1. Simple if Statement

Console.WriteLine("===== IF STATEMENT =====");

int age = 21;

if (age >= 18)
{
    Console.WriteLine("You are eligible to vote.");
}


// 2. if-else Statement

Console.WriteLine("\n===== IF-ELSE STATEMENT =====");

int number = 7;

if (number % 2 == 0)
{
    Console.WriteLine(number + " is Even.");
}
else
{
    Console.WriteLine(number + " is Odd.");
}


// 3. else-if Statement

Console.WriteLine("\n===== ELSE-IF STATEMENT =====");

int marks = 85;

if (marks >= 90)
{
    Console.WriteLine("Grade: A");
}
else if (marks >= 75)
{
    Console.WriteLine("Grade: B");
}
else if (marks >= 60)
{
    Console.WriteLine("Grade: C");
}
else if (marks >= 40)
{
    Console.WriteLine("Grade: D");
}
else
{
    Console.WriteLine("Fail");
}


// 4. Nested if Statement

Console.WriteLine("\n===== NESTED IF STATEMENT =====");

int studentAge = 21;
bool hasID = true;

if (studentAge >= 18)
{
    if (hasID)
    {
        Console.WriteLine("Entry Allowed.");
    }
    else
    {
        Console.WriteLine("ID Card Required.");
    }
}
else
{
    Console.WriteLine("Entry Not Allowed.");
}


// 5. Switch Statement

Console.WriteLine("\n===== SWITCH STATEMENT =====");

int day = 3;

switch (day)
{
    case 1:
        Console.WriteLine("Monday");
        break;

    case 2:
        Console.WriteLine("Tuesday");
        break;

    case 3:
        Console.WriteLine("Wednesday");
        break;

    case 4:
        Console.WriteLine("Thursday");
        break;

    case 5:
        Console.WriteLine("Friday");
        break;

    case 6:
        Console.WriteLine("Saturday");
        break;

    case 7:
        Console.WriteLine("Sunday");
        break;

    default:
        Console.WriteLine("Invalid Day");
        break;
}

Console.WriteLine("\n===============================");