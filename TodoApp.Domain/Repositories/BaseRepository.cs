using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Data.Entities;
using TodoApp.Domain.Enums;
using TodoApp.Domain.Interfaces.Repositories;

namespace TodoApp.Domain.Repositories;

internal abstract class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
{
    protected readonly TodoAppDbContext DbContext;
    private readonly DbSet<T> _dbSet;

    protected BaseRepository(TodoAppDbContext dbContext)
    {
        DbContext = dbContext;
        _dbSet = DbContext.Set<T>();
    }
    
    public T? GetById(Guid id) => _dbSet.Find(id);

    public IEnumerable<T> GetAll() => _dbSet.ToList();

    public ResponseResultType Add(T entity)
    {
        _dbSet.Add(entity);
        return SaveChanges();
    }
    
    public ResponseResultType Update(T entity)
    {
        _dbSet.Update(entity);
        return SaveChanges();
    }

    public ResponseResultType Delete(T entity)
    {
        _dbSet.Remove(entity);
        return SaveChanges();
    }

    public ResponseResultType SaveChanges()
    {
        try
        {
            UpdateTimestamps();

            return DbContext.SaveChanges() > 0
                ? ResponseResultType.Success
                : ResponseResultType.NoChanges;
        }
        catch (DbUpdateException ex)
        {
            Console.Error.WriteLine($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            return ResponseResultType.DatabaseError;
        }
    }

    private void UpdateTimestamps()
    {
        var modifiedEntries = DbContext.ChangeTracker
            .Entries<BaseEntity>()
            .Where(entry => entry.State == EntityState.Modified);

        foreach (var entry in modifiedEntries)
            entry.Entity.UpdatedAt = DateTime.UtcNow;
    }
}