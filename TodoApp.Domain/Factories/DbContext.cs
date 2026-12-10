using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TodoApp.Data;
using TodoApp.Domain.Interfaces.Services;
using TodoApp.Domain.Repositories;
using TodoApp.Domain.Services;

namespace TodoApp.Domain.Factories;

public static class DbContext
{
    private static DbContextOptions<TodoAppDbContext> CreateDbContextOptions()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "TodoApp.Presentation"))
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
        
        var connectionString = configuration.GetConnectionString("Database");
        return new DbContextOptionsBuilder<TodoAppDbContext>().UseNpgsql(connectionString).Options;
    }

    private static TodoAppDbContext CreateDbContext()
    {
        var options = CreateDbContextOptions();
        return new TodoAppDbContext(options);
    }

    public static ITodoListService CreateTodoListService()
    {
        var dbContext = CreateDbContext();
        var todoListService = new TodoListService(new TodoListRepository(dbContext));
        return todoListService;
    }
}