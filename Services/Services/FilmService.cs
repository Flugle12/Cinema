using Data.Repository;
using Domain.Models;
using Services.Interfaces;

namespace Services.Services;

public class FilmService : IFilmService
{
    private readonly IFilmRepository _filmRepository;

    public FilmService(IFilmRepository filmRepository)
    {
        _filmRepository = filmRepository;
    }

    public async Task<Film?> GetByIdAsync(Guid id)
    {
        return await _filmRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Film>> GetAllAsync()
    {
        return await _filmRepository.GetAllAsync();
    }

    public async Task<(Film? Film, string Error)> CreateFilmAsync(string title, string description, float rate, byte[]? poster = null)
    {
        var (film, error) = Film.Create(title, description, rate, poster);
        if (!string.IsNullOrEmpty(error) || film == null)
            return (null, error);

        try
        {
            var createdFilm = await _filmRepository.AddAsync(film);
            return (createdFilm, string.Empty);
        }
        catch (Exception ex)
        {
            return (null, $"Failed to create film: {ex.Message}");
        }
    }

    public async Task<(Film? Film, string Error)> UpdateFilmAsync(Guid id, string title, string description, float rate, byte[]? poster = null)
    {
        var existingFilm = await _filmRepository.GetByIdAsync(id);
        if (existingFilm == null)
            return (null, "Film not found");

        var updatedFilm = Film.CreateFromDatabase(id, title, description, rate, poster);
        
        try
        {
            var result = await _filmRepository.UpdateAsync(updatedFilm);
            return (result, string.Empty);
        }
        catch (Exception ex)
        {
            return (null, $"Failed to update film: {ex.Message}");
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _filmRepository.DeleteAsync(id);
    }

    public async Task<bool> ExistAsync(Guid id)
    {
        return await _filmRepository.ExistsAsync(id);
    }

}