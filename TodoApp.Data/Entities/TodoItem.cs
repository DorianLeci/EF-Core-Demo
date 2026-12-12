namespace TodoApp.Data.Entities;

public class TodoItem : BaseEntity
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsComplete { get; set; }
    
    public DateTime? DueDate { get; set; }

    public int TodoListId { get; set; }
    public TodoList TodoList { get; set; } = null!;
}
