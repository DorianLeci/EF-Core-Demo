namespace TodoApp.Presentation.Helpers;

public static class Reader
{
    public static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? "";
    }

    public static int? ReadInt(string prompt)
    {
        var input = Console.ReadLine();

        return int.TryParse(input, out var result) ? result : null;
    }
    
    public static string ReadMenuChoice(string prompt = "Select an option: ")
    {
        System.Console.Write(prompt);
        return System.Console.ReadLine() ?? "";
    }

    public static bool Confirm(string prompt)
    {
        var input=ReadInput($"{prompt} y/n");
        return input.Equals("y", StringComparison.OrdinalIgnoreCase);
    }
    
    public static void PressAnyKey()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey(intercept: true);
    }
}
