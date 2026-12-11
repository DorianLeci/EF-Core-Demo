using TodoApp.Domain.Factories;
using TodoApp.Presentation.Factories;

namespace TodoApp.Presentation;

public static class Program
{
    public static void Main()
    {
        var todoListService = DbContext.CreateTodoListService();
        MenuFactory.Initialize(todoListService);
        MenuFactory.CreateMainMenu().Run();
    }
}