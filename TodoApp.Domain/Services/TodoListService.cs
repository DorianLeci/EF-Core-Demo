using TodoApp.Data;
using TodoApp.Data.Entities;
using TodoApp.Domain.Enums;
using TodoApp.Domain.Interfaces.Repositories;
using TodoApp.Domain.Interfaces.Services;

namespace TodoApp.Domain.Services;

internal sealed class TodoListService(ITodoListRepository todoListRepository) : ITodoListService
{
    public ResponseResultType CreateList(string name)
    {
        return todoListRepository.NameExists(name) ? ResponseResultType.AlreadyExists : todoListRepository.Add(new TodoList { Name = name });
    }

    public IEnumerable<TodoList> GetActiveLists() => todoListRepository.GetActive();

    public TodoList? GetListWithItems(Guid listId)=> todoListRepository.GetByIdWithItems(listId);

    public ResponseResultType ArchiveList(Guid listId)
    {
        var todoList = todoListRepository.GetByIdWithItems(listId);
        if(todoList == null)
            return  ResponseResultType.NotFound;

        if (todoList.IsArchived || HasIncompleteItems(todoList))
            return ResponseResultType.ValidationError;

        todoList.IsArchived = true;
        return todoListRepository.SaveChanges();
    }

    public ResponseResultType DeleteList(Guid listId)
    {
        var todoList = todoListRepository.GetByIdWithItems(listId);
        if(todoList == null)
            return  ResponseResultType.NotFound;

        if (HasIncompleteItems(todoList))
            return ResponseResultType.ValidationError;
        
        return todoListRepository.Delete(todoList);
    }

    public ResponseResultType AddItem(Guid listId, string title, string? description, DateTime? dueDate)
    {
        var todoList = todoListRepository.GetByIdWithItems(listId);
        if(todoList == null)
            return  ResponseResultType.NotFound;
        
        if(todoList.IsArchived)
            return  ResponseResultType.ValidationError;
        
        if (dueDate < DateTime.UtcNow)
            return ResponseResultType.ValidationError;

        if (todoList.Items.Any(i => i.Title == title))
            return ResponseResultType.AlreadyExists;

        todoList.Items.Add(new TodoItem{ Title = title, Description = description, DueDate = dueDate });
        return todoListRepository.SaveChanges();
    }

    public ResponseResultType CompleteItem(Guid listId, Guid itemId)
    {
        var todoList = todoListRepository.GetByIdWithItems(listId);

        if (todoList == null)
            return ResponseResultType.NotFound; 

        var item=todoList.Items.FirstOrDefault(i => i.Id == itemId);
        
        if(item == null)
            return ResponseResultType.NotFound;
        
        if(item.IsComplete)
            return ResponseResultType.ValidationError;
        
        item.IsComplete = true;
        return todoListRepository.SaveChanges();
    }
    
    private static bool HasIncompleteItems(TodoList todoList) => todoList.Items.Any(i => !i.IsComplete);
}
