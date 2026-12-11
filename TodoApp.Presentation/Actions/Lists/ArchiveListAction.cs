using TodoApp.Domain.Enums;
using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions.Lists;

public class ArchiveListAction : IMenuAction
{
    private readonly ITodoListService _todoListService;

    public ArchiveListAction(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    public string Description => "Archive list";

    public bool Execute()
    {
        var lists = _todoListService.GetActiveLists().ToList();
        var chosenList = ListSelector.Select(lists);

        if (chosenList is null)
        {
            Reader.PressAnyKey();
            return false;

        }
        var responseResult = _todoListService.ArchiveList(chosenList.Id);

        switch (responseResult)
        {
            case ResponseResultType.Success:
                Writer.Success("List archived successfully");
                break;
            case ResponseResultType.ValidationError:
                Writer.Error("List cannot be archived while it has incomplete items");
                break;
            case ResponseResultType.NotFound:
                Writer.Error("List not found");
                break;
            default:
                Writer.Error("Error occurred while archiving list");
                break;
        }

        Reader.PressAnyKey();
        return false;
    }
}