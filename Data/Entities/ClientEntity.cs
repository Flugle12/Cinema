using System;

namespace Data.Entities;

public class ClientEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Phone { get; set; } = string.Empty;
    
    public List<ClientSessionEntity> ClientSessions { get; set; } = new();
}
