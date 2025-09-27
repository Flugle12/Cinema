using System;
using System.Diagnostics.Contracts;
using AutoMapper;
using Data.Entities;
using Domain.Models;

namespace Data.Repository;

public interface IHallRepository : IRepository<Hall> { }
public class HallRepository : BaseRepository<HallEntity, Hall>, IHallRepository
{
    public HallRepository(AppDbContext context, IMapper mapper)
        : base(context, mapper) { }
}
