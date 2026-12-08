namespace TodoApp.Data.Entities;

public class TodoItem : BaseEntity
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsComplete { get; set; }
    
    public DateTime? DueDate { get; set; }

    public Guid TodoListId { get; set; }
    public TodoList TodoList { get; set; } = null!;
}
