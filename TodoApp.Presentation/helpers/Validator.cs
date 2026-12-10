using System.Globalization;

namespace TodoApp.Presentation.Helpers;

public static class Validator
{
    public const string DateFormat = "yyyy-MM-dd HH:mm";

    public static bool IsNotEmpty(string input) => !string.IsNullOrWhiteSpace(input);

    public static bool IsWithinLength(string input, int maxLength) => input.Length <= maxLength;

    public static bool IsInRange(int value, int min, int max) => value >= min && value <= max;
    
    public static bool TryParseDate(string input, out DateTime date) =>
        DateTime.TryParseExact(input, DateFormat, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeLocal | DateTimeStyles.AdjustToUniversal, out date);
}
