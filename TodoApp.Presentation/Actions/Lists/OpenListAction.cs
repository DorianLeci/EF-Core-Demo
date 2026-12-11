using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Factories;
using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions.Lists;

public class OpenListAction : IMenuAction
{
    private readonly ITodoListService _todoListService;

    public OpenListAction(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    public string Description => "Open list";

    public bool Execute()
    {
        var lists = _todoListService.GetActiveLists().ToList();
        var chosenList = ListSelector.Select(lists);

        if (chosenList is null)
        {
            Reader.PressAnyKey();
            return false;
        }

        MenuFactory.CreateListMenu(chosenList.Id).Run();
        return false;
    }
}
