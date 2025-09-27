using System;
using AutoMapper;
using Data.Entities;
using Domain.Models;

namespace Data.Repository;

public interface IClientRepository : IRepository<Client> { }

public class ClientRepository : BaseRepository<ClientEntity, Client>, IClientRepository
{
    public ClientRepository(AppDbContext context, IMapper mapper)
        : base(context, mapper) { }
}
