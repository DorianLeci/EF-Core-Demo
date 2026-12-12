using TodoApp.Domain.Interfaces.Services;
using TodoApp.Domain.Validation;
using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions.Lists;

public class ArchiveListAction : IMenuAction
{
    private readonly ITodoListService _todoListService;

    public ArchiveListAction(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    public string Description => "Archive list";

    public bool Execute()
    {
        var lists = _todoListService.GetActiveLists().ToList();
        if (lists.Count == 0)
        {
            Writer.Info("No active lists");
            Reader.PressAnyKey();
            return false;
        }

        for (var i = 0; i < lists.Count; i++)
            Writer.Info($"{i + 1} - {lists[i].Name}");

        var number = Reader.ReadInt("List number: ");
        if (number is null || !Validator.IsInRange(number.Value, 1, lists.Count))
        {
            Writer.Error("Invalid list number");
            Reader.PressAnyKey();
            return false;
        }

        var chosenList = lists[number.Value - 1];
        var responseResult = _todoListService.ArchiveList(chosenList.Id);

        Writer.Result(responseResult);

        Reader.PressAnyKey();
        return false;
    }
}