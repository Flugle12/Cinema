using System;
using Domain.Models;

namespace Services.Interfaces;

public interface IClientSessionService : IService<ClientSession>
{
    Task<(ClientSession? ClientSession, string Error)> CreateClientSessionAsync(Guid clientId, Guid sessionId);
    Task<IEnumerable<ClientSession>> GetClientSessionsByClientAsync(Guid clientId);
    Task<IEnumerable<ClientSession>> GetClientSessionsBySessionAsync(Guid sessionId);
    Task<int> GetAvailableSeatsCountAsync(Guid sessionId);
}
