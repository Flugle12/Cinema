using System;
using System.Diagnostics.Contracts;
using AutoMapper;
using Data.Entities;
using Domain.Models;

namespace Data.Repository;

public interface IClientSessionRepository : IRepository<ClientSession> { }

public class ClientSessionRepository : BaseRepository<ClientSessionEntity, ClientSession>, IClientSessionRepository
{
    public ClientSessionRepository(AppDbContext context, IMapper mapper)
        : base(context, mapper) { }
}
