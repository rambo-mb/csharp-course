namespace BusinessCard;

class Program
{
    static void Main(string[] args)
    {
        string guest = args.Length > 0 ? args[0] : "Guest";
        Console.WriteLine($"Hello, {guest}");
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