using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Actions;
using TodoApp.Presentation.Actions.Lists;
using TodoApp.Presentation.Interfaces;
using TodoApp.Presentation.Menus;

namespace TodoApp.Presentation.Factories;

public static class TodoListActionsFactory
{
    public static Dictionary<string, IMenuAction> Create(ITodoListService todoListService)
    {
        return new MenuOptions()
            .AddOption("1", new CreateListAction(todoListService))
            .AddOption("2", new ShowListsAction(todoListService))
            .AddOption("3", new ArchiveListAction(todoListService))
            .AddOption("4", new DeleteListAction(todoListService))
            .AddOption("5", new OpenListAction(todoListService))
            .AddOption("0", new ExitAction())
            .Build();
    }
}
