namespace TodoApp.Presentation.Interfaces;

public interface IMenuAction
{
    string Description { get; }
    bool Execute();
}
