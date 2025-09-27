using Data.Repository;
using Domain.Models;
using Services.Interfaces;

namespace Services.Services;

public class ClientSessionService : IClientSessionService
{
    private readonly IClientSessionRepository _clientSessionRepository;
    private readonly IClientRepository _clientRepository;
    private readonly ISessionRepository _sessionRepository;

    public ClientSessionService(
        IClientSessionRepository clientSessionRepository,
        IClientRepository clientRepository,
        ISessionRepository sessionRepository)
    {
        _clientSessionRepository = clientSessionRepository;
        _clientRepository = clientRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<ClientSession?> GetByIdAsync(Guid id)
    {
        return await _clientSessionRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<ClientSession>> GetAllAsync()
    {
        return await _clientSessionRepository.GetAllAsync();
    }

    public async Task<(ClientSession? ClientSession, string Error)> CreateClientSessionAsync(Guid clientId, Guid sessionId)
    {
        var client = await _clientRepository.GetByIdAsync(clientId);
        var session = await _sessionRepository.GetByIdAsync(sessionId);

        if (client == null)
            return (null, "Client not found");
        
        if (session == null)
            return (null, "Session not found");

        var existingClientSessions = await _clientSessionRepository.GetAllAsync();
        var existingBooking = existingClientSessions.FirstOrDefault(cs => 
            cs.ClientId == clientId && cs.SessionId == sessionId);

        if (existingBooking != null)
            return (null, "Client already booked this session");

        var sessionBookings = existingClientSessions.Count(cs => cs.SessionId == sessionId);
        if (sessionBookings >= session.Hall.NumberOfSeats)
            return (null, "No available seats for this session");

        var (clientSession, error) = ClientSession.Create(client, session);
        if (!string.IsNullOrEmpty(error) || clientSession == null)
            return (null, error);

        try
        {
            var createdClientSession = await _clientSessionRepository.AddAsync(clientSession);
            return (createdClientSession, string.Empty);
        }
        catch (Exception ex)
        {
            return (null, $"Failed to create client session: {ex.Message}");
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _clientSessionRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<ClientSession>> GetClientSessionsByClientAsync(Guid clientId)
    {
        var allClientSessions = await _clientSessionRepository.GetAllAsync();
        return allClientSessions.Where(cs => cs.ClientId == clientId);
    }

    public async Task<IEnumerable<ClientSession>> GetClientSessionsBySessionAsync(Guid sessionId)
    {
        var allClientSessions = await _clientSessionRepository.GetAllAsync();
        return allClientSessions.Where(cs => cs.SessionId == sessionId);
    }

    public async Task<int> GetAvailableSeatsCountAsync(Guid sessionId)
    {
        var session = await _sessionRepository.GetByIdAsync(sessionId);
        if (session == null) 
            return 0;

        var sessionBookings = (await GetClientSessionsBySessionAsync(sessionId)).Count();
        return session.Hall.NumberOfSeats - sessionBookings;
    }

    public async Task<bool> ExistAsync(Guid id)
    {
        return await _clientSessionRepository.ExistsAsync(id);
    }

    public Task<ClientSession?> GetByIdASync(Guid id) => GetByIdAsync(id);
}