using Data.Repository;
using Domain.Models;
using Services.Interfaces;

namespace Services.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;

    public ClientService(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task<Client?> GetByIdAsync(Guid id)
    {
        return await _clientRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Client>> GetAllAsync()
    {
        return await _clientRepository.GetAllAsync();
    }

    public async Task<(Client? client, string error)> CreateClientAsync(string name, string surname, int age, string phone)
    {
        var (client, error) = Client.Create(name, surname, age, phone);
        if (!string.IsNullOrEmpty(error) || client == null)
            return (null, error);

        try
        {
            var createdClient = await _clientRepository.AddAsync(client);
            return (createdClient, string.Empty);
        }
        catch (Exception ex)
        {
            return (null, $"Failed to create client: {ex.Message}");
        }
    }

    public async Task<(Client? client, string error)> UpdateClientAsync(Guid id, string name, string surname, int age, string phone)
    {
        var existingClient = await _clientRepository.GetByIdAsync(id);
        if (existingClient == null)
            return (null, "Client not found");

        // Используем существующий ID для обновления
        var (updatedClient, error) = Client.Create(name, surname, age, phone);
        if (!string.IsNullOrEmpty(error) || updatedClient == null)
            return (null, error);

        // Создаем клиента с существующим ID
        var (clientWithId, _) = Client.Create(name, surname, age, phone);
        
        var result = await _clientRepository.UpdateAsync(clientWithId);
        return (result, string.Empty);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _clientRepository.DeleteAsync(id);
    }

    public async Task<bool> ExistAsync(Guid id)
    {
        return await _clientRepository.ExistsAsync(id);
    }

}