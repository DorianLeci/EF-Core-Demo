using Microsoft.EntityFrameworkCore;
using TodoApp.Data.Constants;
using TodoApp.Data.Entities;
using TodoApp.Data.Seed;

namespace TodoApp.Data;

public class TodoAppDbContext(DbContextOptions<TodoAppDbContext> options) : DbContext(options)
{
    public DbSet<TodoList>  TodoLists { get; set; }
    public DbSet<TodoItem> TodoItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TodoList>().HasKey(l => l.Id);
        modelBuilder.Entity<TodoList>().Property(l => l.Name).IsRequired()
            .HasMaxLength(EntityConstraints.TodoListNameMaxLength);
        modelBuilder.Entity<TodoList>().Property(l => l.IsArchived).IsRequired();

        modelBuilder.Entity<TodoList>().HasIndex(l => l.Name).IsUnique();

        modelBuilder.Entity<TodoItem>().HasKey(i => i.Id);

        modelBuilder.Entity<TodoItem>().Property(i => i.Title).IsRequired()
            .HasMaxLength(EntityConstraints.TodoItemTitleMaxLength);

        modelBuilder.Entity<TodoItem>().HasIndex(i => new {i.TodoListId,i.Title}).IsUnique();

    modelBuilder.Entity<TodoItem>().Property(i => i.Description).IsRequired(false).HasMaxLength(EntityConstraints.TodoItemDescriptionMaxLength);
        modelBuilder.Entity<TodoItem>().HasOne(i => i.TodoList).WithMany(l => l.Items).HasForeignKey(i => i.TodoListId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Seed();
    }
}
