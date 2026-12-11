using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Factories;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Menus;

public class ListMenu : BaseMenu
{
    private readonly ITodoListService _todoListService;
    private readonly Guid _listId;

    public ListMenu(ITodoListService todoListService, Guid listId)
    {
        _todoListService = todoListService;
        _listId = listId;
    }

    protected override string Title => _todoListService.GetListWithItems(_listId)?.Name ?? "List";

    protected override Dictionary<string, IMenuAction> BuildOptions() =>
        TodoListItemActionsFactory.Create(_todoListService, _listId);
}
