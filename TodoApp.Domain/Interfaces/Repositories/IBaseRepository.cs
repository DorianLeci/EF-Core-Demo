using TodoApp.Data.Entities;
using TodoApp.Domain.Enums;

namespace TodoApp.Domain.Interfaces.Repositories;

internal interface IBaseRepository<T> where T : BaseEntity
{
    T? GetById(Guid id);
    IEnumerable<T> GetAll();
    ResponseResultType Add(T entity);
    ResponseResultType Update(T entity);
    ResponseResultType Delete(T entity);
    ResponseResultType SaveChanges();
}