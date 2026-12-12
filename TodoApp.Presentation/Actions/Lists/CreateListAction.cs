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
        var name = Reader.ReadInput("List name: ");
        var result = _todoListService.CreateList(name);

        Writer.Result(result);

        Reader.PressAnyKey();
        return false;
    }
}
