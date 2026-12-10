using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Data.Entities;
using TodoApp.Domain.Interfaces.Repositories;

namespace TodoApp.Domain.Repositories;

internal sealed class TodoListRepository(TodoAppDbContext dbContext) : BaseRepository<TodoList>(dbContext), ITodoListRepository
{
    public bool NameExists(string name) => DbContext.TodoLists.Any(l => l.Name == name);

    public IEnumerable<TodoList> GetActive() => DbContext.TodoLists.Where(l => !l.IsArchived).ToList();

    public TodoList? GetByIdWithItems(Guid id) =>
        DbContext.TodoLists
            .Include(l => l.Items)
            .FirstOrDefault(l => l.Id == id);
}
