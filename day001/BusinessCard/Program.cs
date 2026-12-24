namespace BusinessCard;

class Program
{
    static void Main(string[] args)
    {
        // TODO: handle missing name (day 3)
        Console.WriteLine($"Hello, {args[0]}");
        Console.WriteLine();

        string name = "IZZATJON QODIROV";
        string job = "Software Engineer";
        string city = "Tashkent";
        string email = "qodirov.izzatjon.rambo.mb@gmail.com";
        string github = "github.com/rambo-mb";

        string logo = """
                   ██╗ ██████╗
                   ██║██╔═══██╗
                   ██║██║   ██║
                   ██║██║▄▄ ██║
                   ██║╚██████╔╝
                   ╚═╝ ╚══▀▀═╝
""";

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(logo);
        Console.ResetColor();

        Console.WriteLine("╔════════════════════════════════════════════════╗");

        Console.WriteLine("║                                                ║");

        Console.Write("║   ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($"{name,-45}");
        Console.ResetColor();
        Console.WriteLine("║");

        Console.WriteLine($"║   {job,-45}║");

        Console.WriteLine("║                                                ║");

        Console.Write("║   ");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"{"City:",-8}");
        Console.ResetColor();
        Console.Write($"{city,-37}");
        Console.WriteLine("║");

        Console.Write("║   ");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"{"Email:",-8}");
        Console.ResetColor();
        Console.Write($"{email,-37}");
        Console.WriteLine("║");

        Console.Write("║   ");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"{"GitHub:",-8}");
        Console.ResetColor();
        Console.Write($"{github,-37}");
        Console.WriteLine("║");

        Console.WriteLine("║                                                ║");

        Console.WriteLine("╚════════════════════════════════════════════════╝");
    }
}