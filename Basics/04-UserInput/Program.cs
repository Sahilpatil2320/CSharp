// Student Information using User Input

Console.Write("Enter your name: ");
string name = Console.ReadLine() ?? "";

Console.Write("Enter your age: ");
int age = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter your CGPA: ");
double cgpa = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter your grade: ");
char grade = Convert.ToChar(Console.ReadLine());

Console.Write("Are you a student? (true/false): ");
bool isStudent = Convert.ToBoolean(Console.ReadLine());

// Display information

Console.WriteLine("\n===== STUDENT DETAILS =====");

Console.WriteLine("Name       : " + name);
Console.WriteLine("Age        : " + age);
Console.WriteLine("CGPA       : " + cgpa);
Console.WriteLine("Grade      : " + grade);
Console.WriteLine("Is Student : " + isStudent);

Console.WriteLine("===========================");