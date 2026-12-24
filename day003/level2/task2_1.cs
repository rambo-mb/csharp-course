Console.WriteLine("""
┌─────────────────────────────┐
│       GRADE CALCULATOR      │
└─────────────────────────────┘
""");

Console.Write("Enter score (0-100): ");

string input = Console.ReadLine() ?? string.Empty;
if (!int.TryParse(input, out int score))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"  \"{input}\" is not a valid integer.");
    Console.ResetColor();
    return;
}

if (score < 0 || score > 100)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Score must be between 0 and 100.");
    Console.ResetColor();
    return;
}

Console.WriteLine();

string grade = score switch
{
    >= 90 => "A",
    >= 75 => "B",
    >= 60 => "C",
    _ => "F"
};

string comment = grade switch
{
    "A" => "Excellent",
    "B" => "Good",
    "C" => "Satisfactory",
    _ => "Fail"
};

Console.WriteLine($"  Score: {score}");

Console.ForegroundColor = grade switch
{
    "A" => ConsoleColor.Green,
    "B" => ConsoleColor.Cyan,
    "C" => ConsoleColor.Yellow,
    _ => ConsoleColor.Red
};

Console.WriteLine($"  Grade: {grade} ({comment})");
Console.ResetColor();