using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions.Items;

public class AddItemAction : IMenuAction
{
    private readonly ITodoListService _todoListService;
    private readonly int _listId;

    public AddItemAction(ITodoListService todoListService, int listId)
    {
        _todoListService = todoListService;
        _listId = listId;
    }

    public string Description => "Add item";

    public bool Execute()
    {
        var title = Reader.ReadInput("Title: ");
        var descriptionInput = Reader.ReadInput("Description (optional): ");
        var description = string.IsNullOrEmpty(descriptionInput) ? null : descriptionInput;
        var dueDate = ReadDueDate();

        var responseResult = _todoListService.AddItem(_listId, title, description, dueDate);

        Writer.Result(responseResult);

        Reader.PressAnyKey();
        return false;
    }

    private static DateTime? ReadDueDate()
    {
        while (true)
        {
            var input = Reader.ReadInput($"Due date ({DateHelper.DateFormat}, optional): ");

            if (string.IsNullOrEmpty(input))
                return null;

            if (DateHelper.TryParseDate(input, out var dueDate))
                return dueDate;

            Writer.Error($"Invalid date. Use format {DateHelper.DateFormat}, e.g. 2026-12-31 14:30");
        }
    }
}
