using TodoApp.Data.Constants;
using TodoApp.Domain.Enums;
using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions.Items;

public class AddItemAction : IMenuAction
{
    private readonly ITodoListService _todoListService;
    private readonly Guid _listId;

    public AddItemAction(ITodoListService todoListService, Guid listId)
    {
        _todoListService = todoListService;
        _listId = listId;
    }

    public string Description => "Add item";

    public bool Execute()
    {
        var title = ReadTitle();

        if (title is null)
        {
            Writer.Info("Cancelled");
            Reader.PressAnyKey();
            return false;
        }

        var description = ReadDescription();
        var dueDate = ReadDueDate();

        var responseResult = _todoListService.AddItem(_listId, title, description, dueDate);

        switch (responseResult)
        {
            case ResponseResultType.Success:
                Writer.Success("Item added successfully");
                break;
            case ResponseResultType.AlreadyExists:
                Writer.Error("An item with that title already exists in this list");
                break;
            case ResponseResultType.ValidationError:
                Writer.Error("Item cannot be added: the due date is in the past or the list is archived");
                break;
            case ResponseResultType.NotFound:
                Writer.Error("List not found");
                break;
            default:
                Writer.Error("Error occurred while adding item");
                break;
        }

        Reader.PressAnyKey();
        return false;
    }

    private static string? ReadTitle()
    {
        while (true)
        {
            var title = Reader.ReadInput("Title: ");

            if (!Validator.IsNotEmpty(title))
                Writer.Error("Title cannot be empty");
            else if (!Validator.IsWithinLength(title, EntityConstraints.TodoItemTitleMaxLength))
                Writer.Error($"Title can have at most {EntityConstraints.TodoItemTitleMaxLength} characters");
            else
                return title;

            if (Reader.Confirm("Cancel?"))
                return null;
        }
    }

    private static string? ReadDescription()
    {
        while (true)
        {
            var description = Reader.ReadInput("Description (optional): ");

            if (string.IsNullOrEmpty(description))
                return null;

            if (Validator.IsWithinLength(description, EntityConstraints.TodoItemDescriptionMaxLength))
                return description;

            Writer.Error($"Description can have at most {EntityConstraints.TodoItemDescriptionMaxLength} characters");
        }
    }

    private static DateTime? ReadDueDate()
    {
        while (true)
        {
            var input = Reader.ReadInput($"Due date ({Validator.DateFormat}, optional): ");

            if (string.IsNullOrEmpty(input))
                return null;

            if (Validator.TryParseDate(input, out var dueDate))
                return dueDate;

            Writer.Error($"Invalid date. Use format {Validator.DateFormat}, e.g. 2026-12-31 14:30");
        }
    }
}
