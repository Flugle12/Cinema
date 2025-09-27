using System;
using Domain.Models;

namespace Services.Interfaces;

public interface IFilmService : IService<Film>
{
     Task<(Film? Film, string Error)> CreateFilmAsync(string title, string description, float rate, byte[]? poster = null);
    Task<(Film? Film, string Error)> UpdateFilmAsync(Guid id, string title, string description, float rate, byte[]? poster = null);
}
