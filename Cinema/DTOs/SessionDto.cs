using System.ComponentModel.DataAnnotations;

namespace Cinema.DTOs;

public class SessionDto
{
    public Guid Id { get; set; }
    public DateTime SessionTime { get; set; }
    public Guid FilmId { get; set; }
    public string FilmTitle { get; set; }
    public Guid HallId { get; set; }
    public int HallCapacity { get; set; }
    public int AvailableSeats { get; set; }
}

public class CreateSessionDto
{
    [Required]
    public Guid FilmId { get; set; }

    [Required]
    public Guid HallId { get; set; }

    [Required]
    public DateTime SessionTime { get; set; }
}

public class UpdateSessionDto
{
    [Required]
    public Guid FilmId { get; set; }

    [Required]
    public Guid HallId { get; set; }

    [Required]
    public DateTime SessionTime { get; set; }
}