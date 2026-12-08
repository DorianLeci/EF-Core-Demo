using TodoApp.Data.Entities;
using TodoApp.Domain.Enums;

namespace TodoApp.Domain.Interfaces.Services;

public interface ITodoListService
{
    ResponseResultType CreateList(string name);
    IEnumerable<TodoList> GetActiveLists();
    TodoList? GetListWithItems(Guid listId);
    ResponseResultType ArchiveList(Guid listId);
    ResponseResultType DeleteList(Guid listId);

    ResponseResultType AddItem(Guid listId, string title, string? description, DateTime? dueDate);
    ResponseResultType CompleteItem(Guid listId, Guid itemId);
}
