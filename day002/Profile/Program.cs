Console.Write("Enter your name: ");
string? name = Console.ReadLine();

Console.Write("Enter your age: ");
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