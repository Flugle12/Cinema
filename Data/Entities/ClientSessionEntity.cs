using System;

namespace Data.Entities;

public class ClientSessionEntity : BaseEntity
{
    public Guid ClientId { get; set; }
    public Guid SessionId { get; set; }
    public ClientEntity Client { get; set; } = null!;
    public SessionEntity Session { get; set; } = null!;
}
