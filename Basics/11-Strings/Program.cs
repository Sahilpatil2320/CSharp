// C# Strings

// 1. String Declaration

Console.WriteLine("===== STRING DECLARATION =====");

string name = "Sahil";
string city = "Kolhapur";

Console.WriteLine("Name: " + name);
Console.WriteLine("City: " + city);


// 2. String Length

Console.WriteLine("\n===== STRING LENGTH =====");

string message = "Hello CSharp";

Console.WriteLine("Message: " + message);
Console.WriteLine("Length: " + message.Length);


// 3. Accessing Characters

Console.WriteLine("\n===== ACCESSING CHARACTERS =====");

string word = "Programming";

Console.WriteLine("First Character: " + word[0]);
Console.WriteLine("Last Character: " + word[word.Length - 1]);


// 4. String Concatenation

Console.WriteLine("\n===== STRING CONCATENATION =====");

string firstName = "Sahil";
string lastName = "Patil";

string fullName = firstName + " " + lastName;

Console.WriteLine("Full Name: " + fullName);


// 5. String Interpolation

Console.WriteLine("\n===== STRING INTERPOLATION =====");

int age = 21;
double cgpa = 8.02;

Console.WriteLine($"My name is {fullName}.");
Console.WriteLine($"My age is {age}.");
Console.WriteLine($"My CGPA is {cgpa}.");


// 6. Uppercase and Lowercase

Console.WriteLine("\n===== CASE CONVERSION =====");

string language = "CSharp Programming";

Console.WriteLine("Uppercase: " + language.ToUpper());
Console.WriteLine("Lowercase: " + language.ToLower());


// 7. Contains, StartsWith and EndsWith

Console.WriteLine("\n===== STRING SEARCHING =====");

string technology = "CSharp Programming";

Console.WriteLine(technology.Contains("Sharp"));
Console.WriteLine(technology.StartsWith("CSharp"));
Console.WriteLine(technology.EndsWith("Programming"));


// 8. IndexOf

Console.WriteLine("\n===== INDEX OF =====");

string programming = "CSharp Programming";

Console.WriteLine("Index of P: " + programming.IndexOf('P'));
Console.WriteLine("Index of Java: " + programming.IndexOf("Java"));


// 9. Substring

Console.WriteLine("\n===== SUBSTRING =====");

string course = "CSharp Programming";

Console.WriteLine(course.Substring(0, 6));
Console.WriteLine(course.Substring(7));


// 10. Replace

Console.WriteLine("\n===== REPLACE =====");

string sentence = "I love Java";

string updatedSentence = sentence.Replace("Java", "CSharp");

Console.WriteLine(updatedSentence);


// 11. Trim

Console.WriteLine("\n===== TRIM =====");

string input = "   Hello CSharp   ";

Console.WriteLine("Original: [" + input + "]");
Console.WriteLine("Trimmed: [" + input.Trim() + "]");


// 12. Split

Console.WriteLine("\n===== SPLIT =====");

string skills = "Java,CSharp,SQL,React";

string[] skillArray = skills.Split(',');

foreach (string skill in skillArray)
{
    Console.WriteLine(skill);
}


// 13. String Comparison

Console.WriteLine("\n===== STRING COMPARISON =====");

string value1 = "Hello";
string value2 = "hello";

Console.WriteLine(value1 == value2);

Console.WriteLine(
    string.Equals(
        value1,
        value2,
        StringComparison.OrdinalIgnoreCase
    )
);


// 14. Empty and Null Strings

Console.WriteLine("\n===== EMPTY AND NULL =====");

string emptyText = "";
string? nullText = null;

Console.WriteLine(string.IsNullOrEmpty(emptyText));
Console.WriteLine(string.IsNullOrEmpty(nullText));
Console.WriteLine(string.IsNullOrWhiteSpace("   "));


Console.WriteLine("\n==============================");