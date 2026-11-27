// C# Arrays

// 1. Array Declaration and Initialization

Console.WriteLine("===== ARRAY DECLARATION =====");

int[] marks = { 85, 90, 78, 88, 95 };

Console.WriteLine("First Mark: " + marks[0]);
Console.WriteLine("Second Mark: " + marks[1]);
Console.WriteLine("Last Mark: " + marks[marks.Length - 1]);


// 2. Array Length

Console.WriteLine("\n===== ARRAY LENGTH =====");

Console.WriteLine("Total Elements: " + marks.Length);


// 3. Updating Array Elements

Console.WriteLine("\n===== UPDATE ARRAY =====");

marks[2] = 80;

Console.WriteLine("Updated Third Mark: " + marks[2]);


// 4. Traversing Array using for Loop

Console.WriteLine("\n===== FOR LOOP =====");

for (int i = 0; i < marks.Length; i++)
{
    Console.WriteLine("Marks[" + i + "] = " + marks[i]);
}


// 5. Traversing Array using foreach Loop

Console.WriteLine("\n===== FOREACH LOOP =====");

foreach (int mark in marks)
{
    Console.WriteLine(mark);
}


// 6. Finding Sum and Average

Console.WriteLine("\n===== SUM AND AVERAGE =====");

int sum = 0;

for (int i = 0; i < marks.Length; i++)
{
    sum += marks[i];
}

double average = (double)sum / marks.Length;

Console.WriteLine("Total Marks: " + sum);
Console.WriteLine("Average: " + average);


// 7. Finding Maximum and Minimum

Console.WriteLine("\n===== MAXIMUM AND MINIMUM =====");

int maximum = marks[0];
int minimum = marks[0];

foreach (int mark in marks)
{
    if (mark > maximum)
    {
        maximum = mark;
    }

    if (mark < minimum)
    {
        minimum = mark;
    }
}

Console.WriteLine("Maximum Marks: " + maximum);
Console.WriteLine("Minimum Marks: " + minimum);

// 8. Searching an Element

Console.WriteLine("\n===== SEARCH ELEMENT =====");

int searchValue = 88;
bool found = false;

for (int i = 0; i < marks.Length; i++)
{
    if (marks[i] == searchValue)
    {
        Console.WriteLine("Element found at index: " + i);
        found = true;
        break;
    }
}

if (!found)
{
    Console.WriteLine("Element not found.");
}

// 9. Array Creation using new Keyword

Console.WriteLine("\n===== ARRAY USING NEW =====");

int[] numbers = new int[5];

numbers[0] = 10;
numbers[1] = 20;
numbers[2] = 30;
numbers[3] = 40;
numbers[4] = 50;

foreach (int number in numbers)
{
    Console.WriteLine(number);
}

Console.WriteLine("\n============================");