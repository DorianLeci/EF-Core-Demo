using TodoApp.Data.Entities;
using TodoApp.Domain.Enums;

namespace TodoApp.Domain.Interfaces.Services;

public interface ITodoListService
{
    ResponseResultType CreateList(string name);
    IEnumerable<TodoList> GetActiveLists();
    TodoList? GetListWithItems(int listId);
    ResponseResultType ArchiveList(int listId);
    ResponseResultType DeleteList(int listId);

    ResponseResultType AddItem(int listId, string title, string? description, DateTime? dueDate);
    ResponseResultType CompleteItem(int listId, int itemId);
}
