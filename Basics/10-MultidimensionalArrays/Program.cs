// C# Multidimensional Arrays

// 1. Two-Dimensional Array

Console.WriteLine("===== 2D ARRAY =====");

int[,] matrix =
{
    { 10, 20, 30 },
    { 40, 50, 60 },
    { 70, 80, 90 }
};

Console.WriteLine("Rows: " + matrix.GetLength(0));
Console.WriteLine("Columns: " + matrix.GetLength(1));


// 2. Accessing Elements

Console.WriteLine("\n===== ACCESSING ELEMENTS =====");

Console.WriteLine("First Element: " + matrix[0, 0]);
Console.WriteLine("Element at [1,2]: " + matrix[1, 2]);


// 3. Traversing 2D Array

Console.WriteLine("\n===== TRAVERSING 2D ARRAY =====");

for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        Console.Write(matrix[i, j] + "\t");
    }

    Console.WriteLine();
}


// 4. Sum of All Elements

Console.WriteLine("\n===== SUM OF ELEMENTS =====");

int sum = 0;

for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        sum += matrix[i, j];
    }
}

Console.WriteLine("Total Sum: " + sum);


// 5. Three-Dimensional Array

Console.WriteLine("\n===== 3D ARRAY =====");

int[,,] values = new int[2, 2, 2];

values[0, 0, 0] = 10;
values[0, 0, 1] = 20;
values[0, 1, 0] = 30;
values[0, 1, 1] = 40;

values[1, 0, 0] = 50;
values[1, 0, 1] = 60;
values[1, 1, 0] = 70;
values[1, 1, 1] = 80;

for (int i = 0; i < values.GetLength(0); i++)
{
    Console.WriteLine("Layer " + i);

    for (int j = 0; j < values.GetLength(1); j++)
    {
        for (int k = 0; k < values.GetLength(2); k++)
        {
            Console.Write(values[i, j, k] + "\t");
        }

        Console.WriteLine();
    }
}


// 6. Jagged Array

Console.WriteLine("\n===== JAGGED ARRAY =====");

int[][] numbers =
{
    new int[] { 10, 20 },
    new int[] { 30, 40, 50 },
    new int[] { 60, 70, 80, 90 }
};

for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine("Row " + i);

    for (int j = 0; j < numbers[i].Length; j++)
    {
        Console.Write(numbers[i][j] + "\t");
    }

    Console.WriteLine();
}


Console.WriteLine("\n=============================");