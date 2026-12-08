namespace TodoApp.Data.Entities;

public class TodoList : BaseEntity
{
    public string Name { get; set; } = null!;
    public bool IsArchived { get; set; }

    public ICollection<TodoItem> Items { get; set; } = [];
}
