using Microsoft.EntityFrameworkCore;
using TodoApp.Data.Entities;

namespace TodoApp.Data.Seed;

public static class DataSeed
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private const int GroceriesListId = 1;
    private const int StudyListId = 2;

    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoList>().HasData(
            new TodoList
            {
                Id = GroceriesListId,
                Name = "Groceries",
                IsArchived = false,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new TodoList
            {
                Id = StudyListId,
                Name = "Study",
                IsArchived = false,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            });

        modelBuilder.Entity<TodoItem>().HasData(
            new TodoItem
            {
                Id = 1,
                Title = "Buy milk",
                Description = "Two liters",
                IsComplete = false,
                TodoListId = GroceriesListId,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new TodoItem
            {
                Id = 2,
                Title = "Buy bread",
                IsComplete = true,
                TodoListId = GroceriesListId,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new TodoItem
            {
                Id = 3,
                Title = "Read about EF Core",
                IsComplete = false,
                TodoListId = StudyListId,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            });
    }
}
