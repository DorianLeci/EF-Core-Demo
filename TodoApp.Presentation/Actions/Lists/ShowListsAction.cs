using TodoApp.Domain.Interfaces.Services;
using TodoApp.Presentation.Helpers;
using TodoApp.Presentation.Interfaces;

namespace TodoApp.Presentation.Actions.Lists;

public class ShowListsAction : IMenuAction
{
    private readonly ITodoListService _todoListService;

    public ShowListsAction(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    public string Description => "Show todo lists";

    public bool Execute()
    {
        var lists = _todoListService.GetActiveLists().ToList();

        if (lists.Count == 0)
            Writer.Info("No active todo lists");

        foreach (var list in lists)
        {
            var listWithItems = _todoListService.GetListWithItems(list.Id);

            if (listWithItems is null)
                continue;

            var doneCount = listWithItems.Items.Count(i => i.IsComplete);
            var notDoneCount = listWithItems.Items.Count - doneCount;

            Writer.Info($"\n{listWithItems.Name} (done: {doneCount}, not done: {notDoneCount})");

            if (listWithItems.Items.Count == 0)
            {
                Writer.Info("Todo list has no items");
                continue;
            }

            foreach (var item in listWithItems.Items)
            {
                var status = item.IsComplete ? "[x]" : "[ ]";
                Writer.Info($"{status} {item.Title}");

                if (item.Description is not null)
                    Writer.Info($"Description: {item.Description}");

                if (item.DueDate is not null)
                    Writer.Info($"Due: {item.DueDate.Value.ToLocalTime().ToString(DateHelper.DateFormat)}");
            }
        }

        Reader.PressAnyKey();
        return false;
    }
}
