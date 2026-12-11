using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Menus;

namespace TodoApp.Presentation.Factories;

public static class MenuFactory
{
    private static ITodoListService _todoListService = null!;

    public static void Initialize(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    public static BaseMenu CreateMainMenu() =>
        new MainMenu(_todoListService);

    public static BaseMenu CreateListMenu(Guid listId) =>
        new ListMenu(_todoListService, listId);
}
