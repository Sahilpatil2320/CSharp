// C# Operators

// 1. Arithmetic Operators

int a = 20;
int b = 10;

Console.WriteLine("===== ARITHMETIC OPERATORS =====");

Console.WriteLine("Addition       : " + (a + b));
Console.WriteLine("Subtraction    : " + (a - b));
Console.WriteLine("Multiplication : " + (a * b));
Console.WriteLine("Division       : " + (a / b));
Console.WriteLine("Modulus        : " + (a % b));


// 2. Assignment Operators

Console.WriteLine("\n===== ASSIGNMENT OPERATORS =====");

int number = 10;

number += 5;
Console.WriteLine("After += 5 : " + number);

number -= 3;
Console.WriteLine("After -= 3 : " + number);

number *= 2;
Console.WriteLine("After *= 2 : " + number);

number /= 4;
Console.WriteLine("After /= 4 : " + number);


// 3. Relational Operators

Console.WriteLine("\n===== RELATIONAL OPERATORS =====");

int x = 20;
int y = 15;

Console.WriteLine("x == y : " + (x == y));
Console.WriteLine("x != y : " + (x != y));
Console.WriteLine("x > y  : " + (x > y));
Console.WriteLine("x < y  : " + (x < y));
Console.WriteLine("x >= y : " + (x >= y));
Console.WriteLine("x <= y : " + (x <= y));


// 4. Logical Operators

Console.WriteLine("\n===== LOGICAL OPERATORS =====");

int age = 21;
bool hasLicense = true;

Console.WriteLine("AND (&&) : " + (age >= 18 && hasLicense));
Console.WriteLine("OR (||)  : " + (age >= 18 || hasLicense));
Console.WriteLine("NOT (!)  : " + (!hasLicense));


// 5. Increment and Decrement Operators

Console.WriteLine("\n===== INCREMENT AND DECREMENT =====");

int count = 5;

count++;
Console.WriteLine("After Increment : " + count);

count--;
Console.WriteLine("After Decrement : " + count);

Console.WriteLine("\n===============================");