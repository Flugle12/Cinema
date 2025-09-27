using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Cinema.DTOs;

namespace Cinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilmsController : ControllerBase
{
    private readonly IFilmService _filmService;
    private readonly ILogger<FilmsController> _logger;

    public FilmsController(IFilmService filmService, ILogger<FilmsController> logger)
    {
        _filmService = filmService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FilmDto>>> GetFilms()
    {
        try
        {
            var films = await _filmService.GetAllAsync();
            var filmDtos = films.Select(f => new FilmDto
            {
                Id = f.Id,
                Title = f.Title,
                Description = f.Description,
                Rate = f.Rate,
                Poster = f.Poster
            });
            return Ok(filmDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting films");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FilmDto>> GetFilm(Guid id)
    {
        try
        {
            var film = await _filmService.GetByIdAsync(id);
            if (film == null)
                return NotFound(new { error = "Film not found" });

            var filmDto = new FilmDto
            {
                Id = film.Id,
                Title = film.Title,
                Description = film.Description,
                Rate = film.Rate,
                Poster = film.Poster
            };
            return Ok(filmDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting film with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<FilmDto>> CreateFilm([FromBody] CreateFilmDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (film, error) = await _filmService.CreateFilmAsync(
                createDto.Title, 
                createDto.Description, 
                createDto.Rate, 
                createDto.Poster);

            if (!string.IsNullOrEmpty(error))
                return BadRequest(new { error });

            var filmDto = new FilmDto
            {
                Id = film.Id,
                Title = film.Title,
                Description = film.Description,
                Rate = film.Rate,
                Poster = film.Poster
            };

            return CreatedAtAction(nameof(GetFilm), new { id = filmDto.Id }, filmDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating film");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<FilmDto>> UpdateFilm(Guid id, [FromBody] UpdateFilmDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (film, error) = await _filmService.UpdateFilmAsync(
                id, updateDto.Title, updateDto.Description, updateDto.Rate, updateDto.Poster);

            if (!string.IsNullOrEmpty(error))
                return BadRequest(new { error });

            if (film == null)
                return NotFound(new { error = "Film not found" });

            var filmDto = new FilmDto
            {
                Id = film.Id,
                Title = film.Title,
                Description = film.Description,
                Rate = film.Rate,
                Poster = film.Poster
            };

            return Ok(filmDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating film with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFilm(Guid id)
    {
        try
        {
            var deleted = await _filmService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { error = "Film not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting film with id {Id}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}