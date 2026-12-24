Console.WriteLine("""
┌─────────────────────────────┐
│          DAY NAME           │
└─────────────────────────────┘
""");

Console.Write("Enter day number (1-7): ");

string input = Console.ReadLine() ?? string.Empty;
if (!int.TryParse(input, out int day))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"  \"{input}\" is not a valid integer.");
    Console.ResetColor();
    return;
}

if (day < 1 || day > 7)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Day must be between 1 and 7.");
    Console.ResetColor();
    return;
}

Console.WriteLine();

// Version 1: switch statement
string name;
switch (day)
{
    case 1:
        name = "Monday";
        break;
    case 2:
        name = "Tuesday";
        break;
    case 3:
        name = "Wednesday";
        break;
    case 4:
        name = "Thursday";
        break;
    case 5:
        name = "Friday";
        break;
    case 6:
        name = "Saturday";
        break;
    case 7:
        name = "Sunday";
        break;
    default:
        name = "Unknown";
        break;
}

// Version 2: switch expression
string name2 = day switch
{
    1 => "Monday",
    2 => "Tuesday",
    3 => "Wednesday",
    4 => "Thursday",
    5 => "Friday",
    6 => "Saturday",
    7 => "Sunday",
    _ => "Unknown"
};

bool isWeekend = day is 6 or 7;
string suffix = isWeekend ? " (weekend)" : "";

if (isWeekend)
{
    Console.ForegroundColor = ConsoleColor.Green;
}

Console.WriteLine($"  Day {day} is {name}{suffix}");

Console.ResetColor();

Console.WriteLine($"  (switch expression: {name2})");