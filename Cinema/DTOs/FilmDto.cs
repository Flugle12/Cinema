using System.ComponentModel.DataAnnotations;

namespace Cinema.DTOs;

public class FilmDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public float Rate { get; set; }
    public byte[] Poster { get; set; }
}

public class CreateFilmDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; }

    [Required]
    [StringLength(1000)]
    public string Description { get; set; }

    [Range(0, 10)]
    public float Rate { get; set; }
    public byte[] Poster { get; set; }
}

public class UpdateFilmDto
{
    [StringLength(200)]
    public string Title { get; set; }

    [StringLength(1000)]
    public string Description { get; set; }

    [Range(0, 10)]
    public float Rate { get; set; }
    public byte[] Poster { get; set; }
}