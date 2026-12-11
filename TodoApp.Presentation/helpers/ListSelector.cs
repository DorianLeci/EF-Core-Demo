using TodoApp.Data.Entities;

namespace TodoApp.Presentation.Helpers;

public static class ListSelector
{
    public static TodoList? Select(List<TodoList> lists)
    {
        if (lists.Count == 0)
        {
            Writer.Info("No active lists");
            return null;
        }

        for (var i = 0; i < lists.Count; i++)
            Writer.Info($"{i + 1} - {lists[i].Name}");

        var number = Reader.ReadInt("List number: ");

        if (number is null || !Validator.IsInRange(number.Value, 1, lists.Count))
        {
            Writer.Error("Invalid list number");
            return null;
        }

        return lists[number.Value - 1];
    }
}
