using Data.Repository;
using Domain.Models;
using Services.Interfaces;

namespace Services.Services;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IFilmRepository _filmRepository;
    private readonly IHallRepository _hallRepository;

    public SessionService(
        ISessionRepository sessionRepository,
        IFilmRepository filmRepository,
        IHallRepository hallRepository)
    {
        _sessionRepository = sessionRepository;
        _filmRepository = filmRepository;
        _hallRepository = hallRepository;
    }

    public async Task<IEnumerable<Session>> GetAllAsync()
    {
        return await _sessionRepository.GetAllAsync();
    }

    public async Task<(Session? Session, string Error)> CreateSessionAsync(Guid filmId, Guid hallId, DateTime sessionTime)
    {
        var film = await _filmRepository.GetByIdAsync(filmId);
        var hall = await _hallRepository.GetByIdAsync(hallId);

        if (film == null)
            return (null, "Film not found");
        
        if (hall == null)
            return (null, "Hall not found");

        var existingSessions = await _sessionRepository.GetAllAsync();
        var conflictingSession = existingSessions.FirstOrDefault(s => 
            s.HallId == hallId && 
            Math.Abs((s.SessionTime - sessionTime).TotalHours) < 3);

        if (conflictingSession != null)
            return (null, "Session time conflicts with existing session in this hall");

        var (session, error) = Session.Create(filmId, hallId, sessionTime, film, hall);
        if (!string.IsNullOrEmpty(error) || session == null)
            return (null, error);

        try
        {
            var createdSession = await _sessionRepository.AddAsync(session);
            return (createdSession, string.Empty);
        }
        catch (Exception ex)
        {
            return (null, $"Failed to create session: {ex.Message}");
        }
    }

    public async Task<(Session? Session, string Error)> UpdateSessionAsync(Guid id, Guid filmId, Guid hallId, DateTime sessionTime)
    {
        var existingSession = await _sessionRepository.GetByIdAsync(id);
        if (existingSession == null)
            return (null, "Session not found");

        var film = await _filmRepository.GetByIdAsync(filmId);
        var hall = await _hallRepository.GetByIdAsync(hallId);

        if (film == null)
            return (null, "Film not found");
        
        if (hall == null)
            return (null, "Hall not found");

        var updatedSession = Session.CreateFromDatabase(id, filmId, hallId, sessionTime, film, hall);
        
        try
        {
            var result = await _sessionRepository.UpdateAsync(updatedSession);
            return (result, string.Empty);
        }
        catch (Exception ex)
        {
            return (null, $"Failed to update session: {ex.Message}");
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _sessionRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<Session>> GetSessionsByFilmAsync(Guid filmId)
    {
        var allSessions = await _sessionRepository.GetAllAsync();
        return allSessions.Where(s => s.FilmId == filmId);
    }

    public async Task<IEnumerable<Session>> GetSessionsByDateAsync(DateTime date)
    {
        var allSessions = await _sessionRepository.GetAllAsync();
        return allSessions.Where(s => s.SessionTime.Date == date.Date);
    }

    public async Task<bool> ExistAsync(Guid id)
    {
        return await _sessionRepository.ExistsAsync(id);
    }

    public async Task<Session?> GetByIdAsync(Guid id)
    {
        return await _sessionRepository.GetByIdAsync(id);
    }
}