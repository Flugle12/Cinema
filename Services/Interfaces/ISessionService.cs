using System;
using Domain.Models;

namespace Services.Interfaces;

public interface ISessionService : IService<Session>
{
    Task<(Session? Session, string Error)> CreateSessionAsync(Guid filmId, Guid hallId, DateTime sessionTime);
    Task<(Session? Session, string Error)> UpdateSessionAsync(Guid id, Guid filmId, Guid hallId, DateTime sessionTime);

    Task<IEnumerable<Session>> GetSessionsByFilmAsync(Guid filmId);
    Task<IEnumerable<Session>> GetSessionsByDateAsync(DateTime date);

}   
