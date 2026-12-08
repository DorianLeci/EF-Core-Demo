using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TodoApp.Data;

namespace TodoApp.Domain.Factories;

public class DbContext
{
    public static DbContextOptions<TodoAppDbContext> CreateDbContextOptions()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "TodoApp.Presentation"))
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
        
        var connectionString = configuration.GetConnectionString("Database");
        return new DbContextOptionsBuilder<TodoAppDbContext>().UseNpgsql(connectionString).Options;
    }
}