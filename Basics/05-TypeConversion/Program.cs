// C# Type Conversion Examples

Console.WriteLine("===== TYPE CONVERSION =====");

// 1. Implicit Conversion
int number = 100;
double doubleNumber = number;

Console.WriteLine("Implicit Conversion:");
Console.WriteLine("Integer: " + number);
Console.WriteLine("Double: " + doubleNumber);

// 2. Explicit Conversion
double price = 99.99;
int convertedPrice = (int)price;

Console.WriteLine("\nExplicit Conversion:");
Console.WriteLine("Original Price: " + price);
Console.WriteLine("Converted Price: " + convertedPrice);

// 3. Convert Method
string age = "21";
int convertedAge = Convert.ToInt32(age);

Console.WriteLine("\nConvert Method:");
Console.WriteLine("Age: " + convertedAge);

// 4. Parse Method
string marks = "85";
int convertedMarks = int.Parse(marks);

Console.WriteLine("\nParse Method:");
Console.WriteLine("Marks: " + convertedMarks);

// 5. TryParse Method
Console.Write("\nEnter a number: ");

string? input = Console.ReadLine();

bool success = int.TryParse(input, out int result);

if (success)
{
    Console.WriteLine("Valid Number: " + result);
}
else
{
    Console.WriteLine("Invalid Input!");
}

Console.WriteLine("===========================");