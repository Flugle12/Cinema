using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Cinema.DTOs;

namespace Cinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HallsController : ControllerBase
{
    private readonly IHallService _hallService;
    private readonly ILogger<HallsController> _logger;

    public HallsController(IHallService hallService, ILogger<HallsController> logger)
    {
        _hallService = hallService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HallDto>>> GetHalls()
    {
        try
        {
            var halls = await _hallService.GetAllAsync();
            var hallDtos = halls.Select(h => new HallDto
            {
                Id = h.Id,
                NumberOfSeats = h.NumberOfSeats
            });
            return Ok(hallDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting halls");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HallDto>> GetHall(Guid id)
    {
        try
        {
            var hall = await _hallService.GetByIdAsync(id);
            if (hall == null)
                return NotFound(new { error = "Hall not found" });

            var hallDto = new HallDto
            {
                Id = hall.Id,
                NumberOfSeats = hall.NumberOfSeats
            };
            return Ok(hallDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting hall with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("{id}/capacity")]
    public async Task<ActionResult<int>> GetHallCapacity(Guid id)
    {
        try
        {
            var capacity = await _hallService.GetHallCapacityAsync(id);
            return Ok(new { capacity });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting hall capacity with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<HallDto>> CreateHall([FromBody] CreateHallDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (hall, error) = await _hallService.CreateHallAsync(createDto.NumberOfSeats);

            if (!string.IsNullOrEmpty(error))
                return BadRequest(new { error });

            var hallDto = new HallDto
            {
                Id = hall.Id,
                NumberOfSeats = hall.NumberOfSeats
            };

            return CreatedAtAction(nameof(GetHall), new { id = hallDto.Id }, hallDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating hall");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<HallDto>> UpdateHall(Guid id, [FromBody] UpdateHallDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (hall, error) = await _hallService.UpdateHallAsync(id, updateDto.NumberOfSeats);

            if (!string.IsNullOrEmpty(error))
                return BadRequest(new { error });

            if (hall == null)
                return NotFound(new { error = "Hall not found" });

            var hallDto = new HallDto
            {
                Id = hall.Id,
                NumberOfSeats = hall.NumberOfSeats
            };

            return Ok(hallDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating hall with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHall(Guid id)
    {
        try
        {
            var (success, error) = await _hallService.DeleteHallAsync(id);
            if (!success)
                return BadRequest(new { error });

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting hall with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}