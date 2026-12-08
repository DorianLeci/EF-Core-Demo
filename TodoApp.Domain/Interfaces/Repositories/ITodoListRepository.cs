using TodoApp.Data.Entities;

namespace TodoApp.Domain.Interfaces.Repositories;

public interface ITodoListRepository : IBaseRepository<TodoList>
{
    bool NameExists(string name);
    IEnumerable<TodoList> GetActive();
    TodoList? GetByIdWithItems(Guid id);
}
