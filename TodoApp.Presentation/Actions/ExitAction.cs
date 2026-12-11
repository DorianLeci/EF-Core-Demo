using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions;

public class ExitAction : IMenuAction
{
    public ExitAction(string description = "Exit")
    {
        Description = description;
    }

    public string Description { get; }

    public bool Execute() => true;
}
