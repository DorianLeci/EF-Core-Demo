using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Actions;
using TodoApp.Presentation.Actions.Items;
using TodoApp.Presentation.Interfaces;
using TodoApp.Presentation.Menus;

namespace TodoApp.Presentation.Factories;

public static class TodoListItemActionsFactory
{
    public static Dictionary<string, IMenuAction> Create(ITodoListService todoListService, Guid listId)
    {
        return new MenuOptions()
            .AddOption("1", new AddItemAction(todoListService, listId))
            .AddOption("2", new CompleteItemAction(todoListService, listId))
            .AddOption("0", new ExitAction("Back"))
            .Build();
    }
}
