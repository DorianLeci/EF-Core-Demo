using TodoApp.Data.Constants;
using TodoApp.Data.Entities;
using TodoApp.Domain.Enums;
using TodoApp.Domain.Interfaces.Repositories;
using TodoApp.Domain.Interfaces.Services;
using TodoApp.Domain.Validation;

namespace TodoApp.Domain.Services;

internal sealed class TodoListService(ITodoListRepository todoListRepository) : ITodoListService
{
    public ResponseResult CreateList(string name)
    {
        if (!Validator.IsNotEmpty(name))
            return ResponseResult.Error(ResponseResultType.ValidationError, "List name cannot be empty.");

        if (!Validator.IsWithinLength(name, EntityConstraints.TodoListNameMaxLength))
            return ResponseResult.Error(ResponseResultType.ValidationError,
                $"List name can have at most {EntityConstraints.TodoListNameMaxLength} characters.");

        if (todoListRepository.NameExists(name))
            return ResponseResult.Error(ResponseResultType.AlreadyExists, "A list with that name already exists.");

        return ResponseResult.FromRepository(todoListRepository.Add(new TodoList { Name = name }), "List created.");
    }

    public IEnumerable<TodoList> GetActiveLists() => todoListRepository.GetActive();

    public TodoList? GetListWithItems(int listId) => todoListRepository.GetByIdWithItems(listId);

    public ResponseResult ArchiveList(int listId)
    {
        var todoList = todoListRepository.GetByIdWithItems(listId);
        if (todoList == null)
            return ResponseResult.Error(ResponseResultType.NotFound, "List not found.");

        if (todoList.IsArchived)
            return ResponseResult.Error(ResponseResultType.ValidationError, "List is already archived.");

        if (HasIncompleteItems(todoList))
            return ResponseResult.Error(ResponseResultType.ValidationError,
                "List cannot be archived while it has incomplete items.");

        todoList.IsArchived = true;
        return ResponseResult.FromRepository(todoListRepository.SaveChanges(), "List archived successfully.");
    }

    public ResponseResult DeleteList(int listId)
    {
        var todoList = todoListRepository.GetByIdWithItems(listId);
        if (todoList == null)
            return ResponseResult.Error(ResponseResultType.NotFound, "List not found.");

        if (HasIncompleteItems(todoList))
            return ResponseResult.Error(ResponseResultType.ValidationError,
                "List cannot be deleted while it has incomplete items.");

        return ResponseResult.FromRepository(todoListRepository.Delete(todoList), "List deleted successfully.");
    }

    public ResponseResult AddItem(int listId, string title, string? description, DateTime? dueDate)
    {
        if (!Validator.IsNotEmpty(title))
            return ResponseResult.Error(ResponseResultType.ValidationError, "Title cannot be empty.");

        if (!Validator.IsWithinLength(title, EntityConstraints.TodoItemTitleMaxLength))
            return ResponseResult.Error(ResponseResultType.ValidationError,
                $"Title can have at most {EntityConstraints.TodoItemTitleMaxLength} characters.");

        if (description is not null && !Validator.IsWithinLength(description, EntityConstraints.TodoItemDescriptionMaxLength))
            return ResponseResult.Error(ResponseResultType.ValidationError,
                $"Description can have at most {EntityConstraints.TodoItemDescriptionMaxLength} characters.");

        var todoList = todoListRepository.GetByIdWithItems(listId);
        if (todoList == null)
            return ResponseResult.Error(ResponseResultType.NotFound, "List not found.");

        if (todoList.IsArchived)
            return ResponseResult.Error(ResponseResultType.ValidationError, "Items cannot be added to an archived list.");

        if (dueDate < DateTime.UtcNow)
            return ResponseResult.Error(ResponseResultType.ValidationError, "Due date cannot be in the past.");

        if (todoList.Items.Any(i => i.Title == title))
            return ResponseResult.Error(ResponseResultType.AlreadyExists,
                "An item with that title already exists in this list.");

        todoList.Items.Add(new TodoItem { Title = title, Description = description, DueDate = dueDate });
        return ResponseResult.FromRepository(todoListRepository.SaveChanges(), "Item added successfully.");
    }

    public ResponseResult CompleteItem(int listId, int itemId)
    {
        var todoList = todoListRepository.GetByIdWithItems(listId);
        if (todoList == null)
            return ResponseResult.Error(ResponseResultType.NotFound, "List not found.");

        var item = todoList.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            return ResponseResult.Error(ResponseResultType.NotFound, "Item not found.");

        if (item.IsComplete)
            return ResponseResult.Error(ResponseResultType.ValidationError, "Item is already completed.");

        item.IsComplete = true;
        return ResponseResult.FromRepository(todoListRepository.SaveChanges(), "Item completed successfully.");
    }

    private static bool HasIncompleteItems(TodoList todoList) => todoList.Items.Any(i => !i.IsComplete);
}
