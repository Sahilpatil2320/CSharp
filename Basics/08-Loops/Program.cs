// C# Loops

// 1. For Loop

Console.WriteLine("===== FOR LOOP =====");

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine("Number: " + i);
}


// 2. While Loop

Console.WriteLine("\n===== WHILE LOOP =====");

int count = 1;

while (count <= 5)
{
    Console.WriteLine("Count: " + count);
    count++;
}


// 3. Do-While Loop

Console.WriteLine("\n===== DO-WHILE LOOP =====");

int number = 1;

do
{
    Console.WriteLine("Number: " + number);
    number++;

} while (number <= 5);


// 4. Foreach Loop

Console.WriteLine("\n===== FOREACH LOOP =====");

int[] numbers = { 10, 20, 30, 40, 50 };

foreach (int value in numbers)
{
    Console.WriteLine("Value: " + value);
}


// 5. Break Statement

Console.WriteLine("\n===== BREAK STATEMENT =====");

for (int i = 1; i <= 10; i++)
{
    if (i == 5)
    {
        break;
    }

    Console.WriteLine(i);
}


// 6. Continue Statement

Console.WriteLine("\n===== CONTINUE STATEMENT =====");

for (int i = 1; i <= 5; i++)
{
    if (i == 3)
    {
        continue;
    }

    Console.WriteLine(i);
}


Console.WriteLine("\n======================");