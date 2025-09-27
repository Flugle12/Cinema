using System;

namespace Domain.Models;

public class Session
{
    public Guid Id { get; }
    public DateTime SessionTime { get; }
    public Guid FilmId { get; }
    public Guid HallId { get; }
    public Film Film { get; }
    public Hall Hall { get; }
    public List<ClientSession> ClientSessions { get; } = new();

    internal Session(Guid id, Guid filmId, Guid hallId, DateTime sessionTime, Film film, Hall hall)
    {
        Id = id;
        SessionTime = sessionTime;
        FilmId = filmId;
        HallId = hallId;
        Film = film;
        Hall = hall;
    }

    public static (Session? Session, string Error) Create(Guid filmId, Guid hallId, DateTime sessionTime, Film film, Hall hall)
    {
        if (sessionTime < DateTime.UtcNow.AddMinutes(-5))
            return (null, "Session cannot be in the past");
        if (sessionTime > DateTime.UtcNow.AddYears(1))
            return (null, "Session cannot be more than 1 year in the future");
        if (film == null)
            return (null, "Film cannot be null");
        if (hall == null)
            return (null, "Hall cannot be null");

        return (new Session(Guid.NewGuid(), filmId, hallId, sessionTime, film, hall), string.Empty);
    }

    public static Session CreateFromDatabase(Guid id, Guid filmId, Guid hallId, DateTime sessionTime, Film film, Hall hall)
    {
        return new Session(id, filmId, hallId, sessionTime, film, hall);
    }
}