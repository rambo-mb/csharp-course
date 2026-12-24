Console.WriteLine("""
┌─────────────────────────────┐
│       LEAP YEAR CHECK       │
└─────────────────────────────┘
""");

Console.Write("Enter a year: ");

string input = Console.ReadLine() ?? string.Empty;
if (!int.TryParse(input, out int year) || year <= 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Year must be a positive number.");
    Console.ResetColor();
    return;
}

Console.WriteLine();

bool div4 = year % 4 == 0;
bool div100 = year % 100 == 0;
bool div400 = year % 400 == 0;

bool isLeap = (div4 && !div100) || div400;

string yes4 = div4 ? "yes" : "no";
string yes100 = div100 ? "yes" : "no";
string yes400 = div400 ? "yes" : "no";

string kind = isLeap ? "a LEAP" : "NOT a leap";

Console.ForegroundColor = isLeap ? ConsoleColor.Green : ConsoleColor.Yellow;
Console.WriteLine($"  {year} is {kind} year");
Console.ResetColor();

Console.WriteLine($"  ÷4: {yes4,-4} ÷100: {yes100,-4} ÷400: {yes400}");


