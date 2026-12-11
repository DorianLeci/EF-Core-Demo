using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Factories;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Menus;

public class MainMenu : BaseMenu
{
    private readonly ITodoListService _todoListService;

    public MainMenu(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    protected override string Title => "Todo App";

    protected override Dictionary<string, IMenuAction> BuildOptions() =>
        TodoListActionsFactory.Create(_todoListService);
}
