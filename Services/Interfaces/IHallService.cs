using System;
using Domain.Models;

namespace Services.Interfaces;

public interface IHallService : IService<Hall>
{
    Task<(Hall? Hall, string Error)> CreateHallAsync(int numberOfSeats);
    Task<(Hall? Hall, string Error)> UpdateHallAsync(Guid id, int numberOfSeats);
    Task<(bool Success, string Error)> DeleteHallAsync(Guid id);
    Task<bool> CanDeleteHallAsync(Guid id);
     Task<int> GetHallCapacityAsync(Guid id);
}
