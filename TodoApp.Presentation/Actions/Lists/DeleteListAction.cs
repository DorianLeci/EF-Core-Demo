using TodoApp.Domain.Enums;
using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions.Lists;

public class DeleteListAction : IMenuAction
{
    private readonly ITodoListService _todoListService;

    public DeleteListAction(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    public string Description => "Delete list";

    public bool Execute()
    {
        var lists = _todoListService.GetActiveLists().ToList();
        var chosenList = ListSelector.Select(lists);

        if (chosenList is null)
        {
            Reader.PressAnyKey();
            return false;
        }

        if (!Reader.Confirm($"Delete list '{chosenList.Name}'?"))
        {
            Writer.Info("Cancelled");
            Reader.PressAnyKey();
            return false;
        }

        var responseResult = _todoListService.DeleteList(chosenList.Id);

        switch (responseResult)
        {
            case ResponseResultType.Success:
                Writer.Success("List deleted successfully");
                break;
            case ResponseResultType.ValidationError:
                Writer.Error("List cannot be deleted while it has incomplete items");
                break;
            case ResponseResultType.NotFound:
                Writer.Error("List not found");
                break;
            default:
                Writer.Error("Error occurred while deleting list");
                break;
        }

        Reader.PressAnyKey();
        return false;
    }
}