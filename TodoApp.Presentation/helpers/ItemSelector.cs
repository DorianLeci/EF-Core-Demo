using TodoApp.Data.Entities;

namespace TodoApp.Presentation.Helpers;

public static class ItemSelector
{
    public static TodoItem? Select(List<TodoItem>? items)
    {
        if (items is null || items.Count == 0)
        {
            Writer.Info("No incomplete items");
            return null;
        }

        for (var i = 0; i < items.Count; i++)
            Writer.Info($"{i + 1} - {items[i].Title}");

        var number = Reader.ReadInt("Item number: ");

        if (number is null || !Validator.IsInRange(number.Value, 1, items.Count))
        {
            Writer.Error("Invalid item number");
            return null;
        }

        return items[number.Value - 1];
    }
}
