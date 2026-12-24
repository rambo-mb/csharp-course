using System.Globalization;

const decimal Tier1Limit = 200m;
const decimal Tier2Limit = 1000m;
const decimal Tier1Rate = 600m;
const decimal Tier2Rate = 1000m;
const decimal Tier3Rate = 1500m;
const decimal GasWinterRate = 1500m;
const decimal GasSummerRate = 1200m;
const decimal WaterRate = 3000m;
const decimal BenefitRate = 0.10m;

Console.WriteLine("""
┌─────────────────────────────┐
│     UTILITY BILL (UZS)      │
└─────────────────────────────┘
""");

Console.Write($"{"Month (1-12):",-20}");
string inputMonth = Console.ReadLine() ?? "";
if (!int.TryParse(inputMonth, out int month) || month < 1 || month > 12)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Month must be a whole number from 1 to 12.");
    Console.ResetColor();
    return;
}

Console.Write($"{"Electricity (kWh):",-20}");
string inputElectricity = Console.ReadLine() ?? "";
if (!decimal.TryParse(inputElectricity.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal electricity) || electricity < 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Electricity must be a number, 0 or more (kWh).");
    Console.ResetColor();
    return;
}

Console.Write($"{"Gas (m³):",-20}");
string inputGas = Console.ReadLine() ?? "";
if (!decimal.TryParse(inputGas.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal gas) || gas < 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Gas must be a number, 0 or more (m³).");
    Console.ResetColor();
    return;
}

Console.Write($"{"Water (m³):",-20}");
string inputWater = Console.ReadLine() ?? "";
if (!decimal.TryParse(inputWater.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal water) || water < 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Water must be a number, 0 or more (m³).");
    Console.ResetColor();
    return;
}

Console.Write($"{"Benefit (y/n):",-20}");
string inputBenefit = (Console.ReadLine() ?? "").Trim().ToLower();
if (inputBenefit is not ("y" or "n"))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Please answer y or n.");
    Console.ResetColor();
    return;
}
bool hasBenefit = inputBenefit == "y";

decimal electricityCost = electricity switch
{
    > Tier2Limit => Tier1Limit * Tier1Rate
                    + (Tier2Limit - Tier1Limit) * Tier2Rate
                    + (electricity - Tier2Limit) * Tier3Rate,
    > Tier1Limit => Tier1Limit * Tier1Rate
                    + (electricity - Tier1Limit) * Tier2Rate,
    _ => electricity * Tier1Rate
};

bool isWinter = month is >= 11 or <= 3;
decimal gasRate = isWinter ? GasWinterRate : GasSummerRate;
decimal gasCost = gas * gasRate;

decimal waterCost = water * WaterRate;

decimal subtotal = electricityCost + gasCost + waterCost;

decimal discount = hasBenefit ? subtotal * BenefitRate : 0m;

decimal total = subtotal - discount;

string line = new string('─', 54);
string season = isWinter ? "winter" : "summer";

Console.WriteLine();
Console.WriteLine($"  {"Service",-15}{"Amount",-14}{"Rate",-15}{"Sum",10}");
Console.WriteLine($"  {line}");
Console.WriteLine($"  {"Electricity",-15}{$"{electricity} kWh",-14}{"tiered",-15}{electricityCost,10:N0}");
Console.WriteLine($"  {"Gas",-15}{$"{gas} m³",-14}{$"{gasRate:N0} ({season})",-15:N0}{gasCost,10:N0}");
Console.WriteLine($"  {"Water",-15}{$"{water} m³",-14}{WaterRate,-15:N0}{waterCost,10:N0}");
Console.WriteLine($"  {line}");
Console.WriteLine($"  {"Subtotal",-44}{subtotal,10:N0}");
if (hasBenefit)
{
    Console.WriteLine($"  {"Benefit -10%",-44}{-discount,10:N0}");
}
Console.WriteLine($"  {line}");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"  {"TOTAL",-44}{total,10:N0}");
Console.ResetColor();
