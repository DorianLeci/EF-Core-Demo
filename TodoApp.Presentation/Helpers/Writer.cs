using TodoApp.Domain.Validation;

namespace TodoApp.Presentation.Helpers;

public static class Writer
{
    public static void Info(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Success(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Error(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Result(ResponseResult result)
    {
        if (result.IsSuccess)
            Success(result.Message);
        else
            Error(result.Message);
    }
}
