using System.Globalization;

const decimal UsdToUzs = 12_205.52m;
const decimal EurToUzs = 13_030.00m;
const decimal RubToUzs = 146.65m;

var us = CultureInfo.GetCultureInfo("en-US");
var de = CultureInfo.GetCultureInfo("de-DE");
var ru = CultureInfo.GetCultureInfo("ru-RU");

Console.WriteLine("""
╔════════════════════════════════════════╗
║         UZS CURRENCY CONVERTER         ║
║     Example rates · not live data      ║
╚════════════════════════════════════════╝
""");
Console.WriteLine();

Console.Write("Enter amount in UZS: ");
string input = Console.ReadLine()!;

decimal uzsAmount = decimal.Parse(input.Replace(" ", ""), CultureInfo.InvariantCulture);
string usd = (uzsAmount / UsdToUzs).ToString("C2", us);
string eur = (uzsAmount / EurToUzs).ToString("C2", de);
string rub = (uzsAmount / RubToUzs).ToString("C2", ru);

Console.WriteLine();
Console.WriteLine($"  {"Currency",-10} {"Rate (UZS)",10} {"Result",16}");
Console.WriteLine("  ──────────────────────────────────────");
Console.WriteLine($"  {"USD",-10} {UsdToUzs.ToString("N2", us),10} {usd,16}");
Console.WriteLine($"  {"EUR",-10} {EurToUzs.ToString("N2", us),10} {eur,16}");
Console.WriteLine($"  {"RUB",-10} {RubToUzs.ToString("N2", us),10} {rub,16}");