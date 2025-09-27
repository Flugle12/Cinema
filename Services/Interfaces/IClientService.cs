using System;
using Domain.Models;

namespace Services.Interfaces;

public interface IClientService : IService<Client>
{
     Task<(Client? client, string error)> CreateClientAsync(string name, string surname, int age, string phone);
    Task<(Client? client, string error)> UpdateClientAsync(Guid id, string name, string surname, int age, string phone);
}
