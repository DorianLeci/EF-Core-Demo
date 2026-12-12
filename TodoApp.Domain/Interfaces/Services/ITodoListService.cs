using TodoApp.Data.Entities;
using TodoApp.Domain.Validation;

namespace TodoApp.Domain.Interfaces.Services;

public interface ITodoListService
{
    ResponseResult CreateList(string name);
    IEnumerable<TodoList> GetActiveLists();
    TodoList? GetListWithItems(int listId);
    ResponseResult ArchiveList(int listId);
    ResponseResult DeleteList(int listId);

    ResponseResult AddItem(int listId, string title, string? description, DateTime? dueDate);
    ResponseResult CompleteItem(int listId, int itemId);
}
