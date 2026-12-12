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

        Writer.Result(responseResult);

        Reader.PressAnyKey();
        return false;
    }
}