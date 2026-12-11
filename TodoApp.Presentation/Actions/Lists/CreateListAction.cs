using TodoApp.Data.Constants;
using TodoApp.Domain.Enums;
using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions.Lists;

public class CreateListAction : IMenuAction
{
    private readonly ITodoListService _todoListService;

    public CreateListAction(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    public string Description => "Create list";

    public bool Execute()
    {
        var name = ReadName();
        if (name is null)
            Writer.Info("Cancelled");
        else
        {
            var result = _todoListService.CreateList(name);

            switch (result)
            {
                case ResponseResultType.Success:
                    Writer.Success("List created.");
                    break;
                case ResponseResultType.AlreadyExists:
                    Writer.Error("A list with that name already exists.");
                    break;
                default:
                    Writer.Error("Error occurred while creating list");
                    break;
            }
        }

        Reader.PressAnyKey();
        return false;
    }

    private static string? ReadName()
    {
        while (true)
        {
            var name = Reader.ReadInput("List name: ");
            if (!Validator.IsNotEmpty(name))
                Writer.Error("Name cannot be empty");
            else if (!Validator.IsWithinLength(name, EntityConstraints.TodoListNameMaxLength))
                Writer.Error($"Name can have at most {EntityConstraints.TodoListNameMaxLength} characters");
            else
                return name;

            if (Reader.Confirm("Cancel?"))
                return null;
        }
    }


}