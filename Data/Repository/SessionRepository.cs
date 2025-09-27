using System;
using AutoMapper;
using Data.Entities;
using Domain.Models;

namespace Data.Repository;

public interface ISessionRepository : IRepository<Session> { }

public class SessionRepository : BaseRepository<SessionEntity, Session>, ISessionRepository 
{
    public SessionRepository(AppDbContext context, IMapper mapper)
        : base(context, mapper) { }
}
