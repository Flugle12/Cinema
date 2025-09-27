using System.ComponentModel.DataAnnotations;

namespace Cinema.DTOs;

public class ClientSessionDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string ClientName { get; set; }
    public Guid SessionId { get; set; }
    public DateTime SessionTime { get; set; }
    public string FilmTitle { get; set; }
}

public class CreateClientSessionDto
{
    [Required]
    public Guid ClientId { get; set; }

    [Required]
    public Guid SessionId { get; set; }
}