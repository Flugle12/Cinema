using System;
using System.Linq.Expressions;

namespace Data.Repository;

public interface IRepository<T> where T : class
{
     // Basic CRUD
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    
    // // Advanced queries
    // Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    // Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
    // Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    
    // // Pagination
    // Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
    //     int pageNumber, 
    //     int pageSize, 
    //     Expression<Func<T, bool>>? predicate = null,
    //     Expression<Func<T, object>>? orderBy = null,
    //     bool ascending = true);
}
