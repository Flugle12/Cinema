using Data.Repository;
using Domain.Models;
using Services.Interfaces;

namespace Services.Services;

public class HallService : IHallService
{
    private readonly IHallRepository _hallRepository;
    private readonly ISessionRepository _sessionRepository;

    public HallService(IHallRepository hallRepository, ISessionRepository sessionRepository)
    {
        _hallRepository = hallRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<Hall?> GetByIdAsync(Guid id)
    {
        return await _hallRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Hall>> GetAllAsync()
    {
        return await _hallRepository.GetAllAsync();
    }

    public async Task<(Hall? Hall, string Error)> CreateHallAsync(int numberOfSeats)
    {
        var (hall, error) = Hall.Create(numberOfSeats);
        if (!string.IsNullOrEmpty(error) || hall == null)
            return (null, error);

        try
        {
            var createdHall = await _hallRepository.AddAsync(hall);
            return (createdHall, string.Empty);
        }
        catch (Exception ex)
        {
            return (null, $"Failed to create hall: {ex.Message}");
        }
    }

    public async Task<(Hall? Hall, string Error)> UpdateHallAsync(Guid id, int numberOfSeats)
    {
        var existingHall = await _hallRepository.GetByIdAsync(id);
        if (existingHall == null)
            return (null, "Hall not found");

        var updatedHall = Hall.CreateFromDatabase(id, numberOfSeats);
        
        try
        {
            var result = await _hallRepository.UpdateAsync(updatedHall);
            return (result, string.Empty);
        }
        catch (Exception ex)
        {
            return (null, $"Failed to update hall: {ex.Message}");
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _hallRepository.DeleteAsync(id);
    }

    public async Task<bool> ExistAsync(Guid id)
    {
        return await _hallRepository.ExistsAsync(id);
    }

    public async Task<(bool Success, string Error)> DeleteHallAsync(Guid id)
    {
        if (!await CanDeleteHallAsync(id))
            return (false, "Hall cannot be deleted because it has associated sessions");

        var deleted = await _hallRepository.DeleteAsync(id);
        return (deleted, deleted ? string.Empty : "Failed to delete hall");
    }

    public async Task<bool> CanDeleteHallAsync(Guid id)
    {
        var sessions = await _sessionRepository.GetAllAsync();
        return !sessions.Any(s => s.HallId == id);
    }

    public async Task<int> GetHallCapacityAsync(Guid id)
    {
        var hall = await _hallRepository.GetByIdAsync(id);
        return hall?.NumberOfSeats ?? 0;
    }

    public Task<Hall?> GetByIdASync(Guid id) => GetByIdAsync(id);
}