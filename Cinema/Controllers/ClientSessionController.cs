using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Cinema.DTOs;

namespace Cinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientSessionsController : ControllerBase
{
    private readonly IClientSessionService _clientSessionService;
    private readonly ILogger<ClientSessionsController> _logger;

    public ClientSessionsController(IClientSessionService clientSessionService, ILogger<ClientSessionsController> logger)
    {
        _clientSessionService = clientSessionService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientSessionDto>>> GetClientSessions()
    {
        try
        {
            var clientSessions = await _clientSessionService.GetAllAsync();
            var clientSessionDtos = clientSessions.Select(cs => new ClientSessionDto
            {
                Id = cs.Id,
                ClientId = cs.ClientId,
                ClientName = $"{cs.Client.Name} {cs.Client.Surname}",
                SessionId = cs.SessionId,
                SessionTime = cs.Session.SessionTime,
                FilmTitle = cs.Session.Film.Title
            });
            return Ok(clientSessionDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting client sessions");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("client/{clientId}")]
    public async Task<ActionResult<IEnumerable<ClientSessionDto>>> GetClientSessionsByClient(Guid clientId)
    {
        try
        {
            var clientSessions = await _clientSessionService.GetClientSessionsByClientAsync(clientId);
            var clientSessionDtos = clientSessions.Select(cs => new ClientSessionDto
            {
                Id = cs.Id,
                ClientId = cs.ClientId,
                ClientName = $"{cs.Client.Name} {cs.Client.Surname}",
                SessionId = cs.SessionId,
                SessionTime = cs.Session.SessionTime,
                FilmTitle = cs.Session.Film.Title
            });
            return Ok(clientSessionDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting client sessions for client {ClientId}", clientId);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("session/{sessionId}")]
    public async Task<ActionResult<IEnumerable<ClientSessionDto>>> GetClientSessionsBySession(Guid sessionId)
    {
        try
        {
            var clientSessions = await _clientSessionService.GetClientSessionsBySessionAsync(sessionId);
            var clientSessionDtos = clientSessions.Select(cs => new ClientSessionDto
            {
                Id = cs.Id,
                ClientId = cs.ClientId,
                ClientName = $"{cs.Client.Name} {cs.Client.Surname}",
                SessionId = cs.SessionId,
                SessionTime = cs.Session.SessionTime,
                FilmTitle = cs.Session.Film.Title
            });
            return Ok(clientSessionDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting client sessions for session {SessionId}", sessionId);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ClientSessionDto>> CreateClientSession([FromBody] CreateClientSessionDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (clientSession, error) = await _clientSessionService.CreateClientSessionAsync(
                createDto.ClientId, createDto.SessionId);

            if (!string.IsNullOrEmpty(error))
                return BadRequest(new { error });

            var clientSessionDto = new ClientSessionDto
            {
                Id = clientSession.Id,
                ClientId = clientSession.ClientId,
                ClientName = $"{clientSession.Client.Name} {clientSession.Client.Surname}",
                SessionId = clientSession.SessionId,
                SessionTime = clientSession.Session.SessionTime,
                FilmTitle = clientSession.Session.Film.Title
            };

            return CreatedAtAction(nameof(GetClientSession), new { id = clientSessionDto.Id }, clientSessionDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating client session");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ClientSessionDto>> GetClientSession(Guid id)
    {
        try
        {
            var clientSession = await _clientSessionService.GetByIdAsync(id);
            if (clientSession == null)
                return NotFound(new { error = "Client session not found" });

            var clientSessionDto = new ClientSessionDto
            {
                Id = clientSession.Id,
                ClientId = clientSession.ClientId,
                ClientName = $"{clientSession.Client.Name} {clientSession.Client.Surname}",
                SessionId = clientSession.SessionId,
                SessionTime = clientSession.Session.SessionTime,
                FilmTitle = clientSession.Session.Film.Title
            };
            return Ok(clientSessionDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting client session with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClientSession(Guid id)
    {
        try
        {
            var deleted = await _clientSessionService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { error = "Client session not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting client session with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}