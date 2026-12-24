using System.Globalization;

Console.Write("Enter your name: ");
string? name = Console.ReadLine();

Console.Write("Enter your age: ");
// TODO: use int.TryParse (day 9)
int age = int.Parse(Console.ReadLine()!);

Console.Write("Enter your city: ");
string? city = Console.ReadLine();

Console.WriteLine("*********************");
Console.WriteLine($"*{"",-19}*");
Console.WriteLine($"* {"Name:",-5} {name,-11} *");
Console.WriteLine($"* {"Age:",-5} {age,-11} *");
Console.WriteLine($"* {"City:",-5} {city,-11} *");
Console.WriteLine($"*{"",-19}*");
Console.WriteLine("*********************");

Console.Write("Enter your weight (kg): ");
// TODO: use double.TryParse (day 9)
double weight = double.Parse(Console.ReadLine()!);

Console.Write("Enter your height (m, e.g. 1.75): ");
// TODO: use double.TryParse (day 9)
string inputHeight = Console.ReadLine()!;
double height = double.Parse(inputHeight.Replace(',', '.'), CultureInfo.InvariantCulture);

double bmi = weight / (height * height);

Console.WriteLine($"Your BMI is {bmi:F1}");