using System;

namespace Services.Interfaces;

public interface IService<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistAsync(Guid id);
    // Task<(T? t, string Error)> CreateAsync();
}
