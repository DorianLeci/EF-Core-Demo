using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Menus;

public abstract class BaseMenu
{
    protected abstract string Title { get; }
    protected abstract Dictionary<string, IMenuAction> BuildOptions();

    public void Run()
    {
        var options = BuildOptions();

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== {Title} ===");

            foreach (var (key, action) in options)
                Console.WriteLine($"{key} - {action.Description}");

            var choice = Reader.ReadInput("Select an option: ");

            if (!options.TryGetValue(choice, out var selectedAction))
            {
                Writer.Error($"Invalid option {choice}");
                Reader.PressAnyKey();
                continue;
            }

            Console.Clear();

            if (selectedAction.Execute())
                return;
        }
    }
}
