using TodoApp.Domain.Interfaces.Services;
using TodoApp.Domain.Validation;
using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions.Items;

public class CompleteItemAction : IMenuAction
{
    private readonly ITodoListService _todoListService;
    private readonly int _listId;

    public CompleteItemAction(ITodoListService todoListService, int listId)
    {
        _todoListService = todoListService;
        _listId = listId;
    }

    public string Description => "Complete item";

    public bool Execute()
    {
        var items = _todoListService.GetListWithItems(_listId)?.Items.Where(i => !i.IsComplete).ToList();
        if (items is null || items.Count == 0)
        {
            Writer.Info("No incomplete items");
            Reader.PressAnyKey();
            return false;
        }

        for (var i = 0; i < items.Count; i++)
            Writer.Info($"{i + 1} - {items[i].Title}");

        var number = Reader.ReadInt("Item number: ");
        if (number is null || !Validator.IsInRange(number.Value, 1, items.Count))
        {
            Writer.Error("Invalid item number");
            Reader.PressAnyKey();
            return false;
        }

        var chosenItem = items[number.Value - 1];

        var responseResult = _todoListService.CompleteItem(_listId, chosenItem.Id);

        Writer.Result(responseResult);

        Reader.PressAnyKey();
        return false;
    }
}
