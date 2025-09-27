using System;

namespace Data.Entities;
// создай бащовую Entity от которой будешь наследоваться к другим 
public class SessionEntity : BaseEntity
{
    public DateTime SessionTime { get; set; }
    
    // Foreign  Key
    public Guid FilmId { get; set; }
    public Guid HallId { get; set; }
    
    // Navigations
    public FilmEntity Film { get; set; } = null!;
    public HallEntity Hall { get; set; } = null!;
    public List<ClientSessionEntity> ClientSessions { get; set; } = new();

}
