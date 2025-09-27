using System.ComponentModel.DataAnnotations;

namespace Cinema.DTOs;

public class ClientDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public int Age { get; set; }
    public string Phone { get; set; }
}

public class CreateClientDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    [StringLength(100)]
    public string Surname { get; set; }

    [Range(0, 150)]
    public int Age { get; set; }

    [Required]
    [Phone]
    public string Phone { get; set; }
}

public class UpdateClientDto
{
    [StringLength(100)]
    public string Name { get; set; }

    [StringLength(100)]
    public string Surname { get; set; }

    [Range(0, 150)]
    public int Age { get; set; }

    [Phone]
    public string Phone { get; set; }
}