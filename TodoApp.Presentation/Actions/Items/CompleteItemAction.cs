using TodoApp.Domain.Enums;
using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions.Items;

public class CompleteItemAction : IMenuAction
{
    private readonly ITodoListService _todoListService;
    private readonly Guid _listId;

    public CompleteItemAction(ITodoListService todoListService, Guid listId)
    {
        _todoListService = todoListService;
        _listId = listId;
    }

    public string Description => "Complete item";

    public bool Execute()
    {
        var items = _todoListService.GetListWithItems(_listId)?.Items.Where(i => !i.IsComplete).ToList();
        var chosenItem = ItemSelector.Select(items);

        if (chosenItem is null)
        {
            Reader.PressAnyKey();
            return false;
        }

        var responseResult = _todoListService.CompleteItem(_listId, chosenItem.Id);

        switch (responseResult)
        {
            case ResponseResultType.Success:
                Writer.Success("Item completed successfully");
                break;
            case ResponseResultType.ValidationError:
                Writer.Error("Item is already completed");
                break;
            case ResponseResultType.NotFound:
                Writer.Error("Item not found");
                break;
            default:
                Writer.Error("Error occurred while completing item");
                break;
        }

        Reader.PressAnyKey();
        return false;
    }
}
