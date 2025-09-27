using System;

namespace Data.Entities;

public class HallEntity : BaseEntity
{
    public int NumberOfSeats { get; set; }    
    public List<SessionEntity> Sessions { get; set; } = new();
}
