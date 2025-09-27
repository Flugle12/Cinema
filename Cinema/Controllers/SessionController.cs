using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Cinema.DTOs;

namespace Cinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionsController : ControllerBase
{
    private readonly ISessionService _sessionService;
    private readonly IClientSessionService _clientSessionService;
    private readonly ILogger<SessionsController> _logger;

    public SessionsController(
        ISessionService sessionService,
        IClientSessionService clientSessionService,
        ILogger<SessionsController> logger)
    {
        _sessionService = sessionService;
        _clientSessionService = clientSessionService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetSessions()
    {
        try
        {
            var sessions = await _sessionService.GetAllAsync();
            var sessionDtos = sessions.Select(s => new SessionDto
            {
                Id = s.Id,
                SessionTime = s.SessionTime,
                FilmId = s.FilmId,
                FilmTitle = s.Film.Title,
                HallId = s.HallId,
                HallCapacity = s.Hall.NumberOfSeats,
                AvailableSeats = s.Hall.NumberOfSeats - s.ClientSessions.Count
            });
            return Ok(sessionDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SessionDto>> GetSession(Guid id)
    {
        try
        {
            var session = await _sessionService.GetByIdAsync(id);
            if (session == null)
                return NotFound(new { error = "Session not found" });

            var sessionDto = new SessionDto
            {
                Id = session.Id,
                SessionTime = session.SessionTime,
                FilmId = session.FilmId,
                FilmTitle = session.Film.Title,
                HallId = session.HallId,
                HallCapacity = session.Hall.NumberOfSeats,
                AvailableSeats = session.Hall.NumberOfSeats - session.ClientSessions.Count
            };
            return Ok(sessionDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting session with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("film/{filmId}")]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetSessionsByFilm(Guid filmId)
    {
        try
        {
            var sessions = await _sessionService.GetSessionsByFilmAsync(filmId);
            var sessionDtos = sessions.Select(s => new SessionDto
            {
                Id = s.Id,
                SessionTime = s.SessionTime,
                FilmId = s.FilmId,
                FilmTitle = s.Film.Title,
                HallId = s.HallId,
                HallCapacity = s.Hall.NumberOfSeats,
                AvailableSeats = s.Hall.NumberOfSeats - s.ClientSessions.Count
            });
            return Ok(sessionDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions for film {FilmId}", filmId);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("date/{date}")]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetSessionsByDate(DateTime date)
    {
        try
        {
            var sessions = await _sessionService.GetSessionsByDateAsync(date);
            var sessionDtos = sessions.Select(s => new SessionDto
            {
                Id = s.Id,
                SessionTime = s.SessionTime,
                FilmId = s.FilmId,
                FilmTitle = s.Film.Title,
                HallId = s.HallId,
                HallCapacity = s.Hall.NumberOfSeats,
                AvailableSeats = s.Hall.NumberOfSeats - s.ClientSessions.Count
            });
            return Ok(sessionDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sessions for date {Date}", date);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("{id}/available-seats")]
    public async Task<ActionResult<int>> GetAvailableSeats(Guid id)
    {
        try
        {
            var availableSeats = await _clientSessionService.GetAvailableSeatsCountAsync(id);
            return Ok(new { availableSeats });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available seats for session {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<SessionDto>> CreateSession([FromBody] CreateSessionDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (session, error) = await _sessionService.CreateSessionAsync(
                createDto.FilmId, createDto.HallId, createDto.SessionTime);

            if (!string.IsNullOrEmpty(error))
                return BadRequest(new { error });

            var sessionDto = new SessionDto
            {
                Id = session.Id,
                SessionTime = session.SessionTime,
                FilmId = session.FilmId,
                FilmTitle = session.Film.Title,
                HallId = session.HallId,
                HallCapacity = session.Hall.NumberOfSeats,
                AvailableSeats = session.Hall.NumberOfSeats
            };

            return CreatedAtAction(nameof(GetSession), new { id = sessionDto.Id }, sessionDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating session");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SessionDto>> UpdateSession(Guid id, [FromBody] UpdateSessionDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (session, error) = await _sessionService.UpdateSessionAsync(
                id, updateDto.FilmId, updateDto.HallId, updateDto.SessionTime);

            if (!string.IsNullOrEmpty(error))
                return BadRequest(new { error });

            if (session == null)
                return NotFound(new { error = "Session not found" });

            var sessionDto = new SessionDto
            {
                Id = session.Id,
                SessionTime = session.SessionTime,
                FilmId = session.FilmId,
                FilmTitle = session.Film.Title,
                HallId = session.HallId,
                HallCapacity = session.Hall.NumberOfSeats,
                AvailableSeats = session.Hall.NumberOfSeats - session.ClientSessions.Count
            };

            return Ok(sessionDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating session with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSession(Guid id)
    {
        try
        {
            var deleted = await _sessionService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { error = "Session not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting session with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}