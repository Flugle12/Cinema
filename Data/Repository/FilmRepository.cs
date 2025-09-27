using System;
using AutoMapper;
using Data.Entities;
using Domain.Models;

namespace Data.Repository;

public interface IFilmRepository : IRepository<Film> { }

public class FilmRepository : BaseRepository<FilmEntity, Film>, IFilmRepository
{
    public FilmRepository(AppDbContext context, IMapper mapper)
        : base(context, mapper) { }
}
