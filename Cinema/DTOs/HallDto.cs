using System.ComponentModel.DataAnnotations;
namespace Cinema.DTOs;

public class HallDto
{
    public Guid Id { get; set; }
    public int NumberOfSeats { get; set; }
}

public class CreateHallDto
{
    [Required]
    [Range(1, 1000)]
    public int NumberOfSeats { get; set; }
}

public class UpdateHallDto
{
    [Range(1, 1000)]
    public int NumberOfSeats { get; set; }
}