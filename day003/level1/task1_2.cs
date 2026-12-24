Console.WriteLine("Enter 3 numbers:");
Console.Write("  a: ");
string inputA = Console.ReadLine() ?? string.Empty;
if (!int.TryParse(inputA, out int numberA))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"  \"{inputA}\" is not a valid integer (a).");
    Console.ResetColor();
    return;
}

Console.Write("  b: ");
string inputB = Console.ReadLine() ?? string.Empty;
if (!int.TryParse(inputB, out int numberB))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"  \"{inputB}\" is not a valid integer (b).");
    Console.ResetColor();
    return;
}

Console.Write("  c: ");
string inputC = Console.ReadLine() ?? string.Empty;
if (!int.TryParse(inputC, out int numberC))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"  \"{inputC}\" is not a valid integer (c).");
    Console.ResetColor();
    return;
}

int max = numberA;

if (numberB > max)
{
    max = numberB;
}
if (numberC > max)
{
    max = numberC;
}

Console.WriteLine($"  Max (if): {max}");
Console.WriteLine($"  Max (Math.Max): {Math.Max(numberA, Math.Max(numberB, numberC))}");

