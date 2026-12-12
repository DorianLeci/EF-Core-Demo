namespace TodoApp.Domain.Validation;

public static class Validator
{
    public static bool IsNotEmpty(string input) => !string.IsNullOrWhiteSpace(input);

    public static bool IsWithinLength(string input, int maxLength) => input.Length <= maxLength;

    public static bool IsInRange(int value, int min, int max) => value >= min && value <= max;
}
