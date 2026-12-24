using System.Globalization;

Console.Write("Enter your name: ");
string name = Console.ReadLine() ?? "";
if (string.IsNullOrWhiteSpace(name))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Name cannot be empty.");
    Console.ResetColor();
    return;
}

Console.Write("Enter your age: ");

string inputAge = Console.ReadLine() ?? "";
if (!int.TryParse(inputAge, out int age) || age < 1 || age > 120)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Age must be between 1 and 120.");
    Console.ResetColor();
    return;
}

Console.Write("Enter your city: ");
string city = Console.ReadLine() ?? "";

Console.WriteLine("*********************");
Console.WriteLine($"*{"",-19}*");
Console.WriteLine($"* {"Name:",-5} {name,-11} *");
Console.WriteLine($"* {"Age:",-5} {age,-11} *");
Console.WriteLine($"* {"City:",-5} {city,-11} *");
Console.WriteLine($"*{"",-19}*");
Console.WriteLine("*********************");

Console.Write("Enter your weight (kg): ");

string inputWeight = Console.ReadLine() ?? "";
if (!double.TryParse(inputWeight.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double weight) || weight <= 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Weight must be a positive number.");
    Console.ResetColor();
    return;
}

Console.Write("Enter your height (m, e.g. 1.75): ");

string inputHeight = Console.ReadLine() ?? "";
if (!double.TryParse(inputHeight.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double height) || height < 0.5 || height > 2.5)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Height must be between 0.5 and 2.5 m.");
    Console.ResetColor();
    return;
}

double bmi = weight / (height * height);

string category = bmi switch
{
    >= 30 => "Obese",
    >= 25 => "Overweight",
    >= 18.5 => "Normal",
    _ => "Underweight"
};

Console.ForegroundColor = category switch
{
    "Normal" => ConsoleColor.Green,
    "Obese" => ConsoleColor.Red,
    "Overweight" or "Underweight" => ConsoleColor.Yellow,
    _ => ConsoleColor.Gray
};

Console.WriteLine($"  Your BMI is {bmi:F1} ({category})");

Console.ResetColor();