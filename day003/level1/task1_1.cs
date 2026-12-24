Console.WriteLine("""
┌─────────────────────────────┐
│       EVEN / ODD CHECK      │
└─────────────────────────────┘
""");

Console.Write("Enter a number: ");
string input = Console.ReadLine() ?? "";
Console.WriteLine();

if (!int.TryParse(input, out int number))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\"{input}\" is not a valid integer.");
    Console.ResetColor();
    return;
}
bool isOdd = number % 2 != 0;
string kind = isOdd ? "ODD" : "EVEN";

Console.ForegroundColor = isOdd ? ConsoleColor.Yellow : ConsoleColor.Green;
Console.WriteLine($"  {number} is {kind}");

Console.ResetColor();