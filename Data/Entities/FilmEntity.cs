using System;

namespace Data.Entities;

public class FilmEntity : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public float Rate { get; set; }
    public byte[]? Poster { get; set; }
    
    public List<SessionEntity> Sessions { get; set; } = new();
}
