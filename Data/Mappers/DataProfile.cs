using System;
using AutoMapper;
using Data.Entities;
using Domain.Models;

namespace Data.Mapper;

public class DataProfile : Profile
{
    public DataProfile()
    {
        // Client mapping
        CreateMap<ClientEntity, Client>()
            .ConstructUsing(src => Client.CreateFromDatabase(src.Id, src.Name, src.Surname, src.Age, src.Phone))
            .ReverseMap()
            .ForMember(dest => dest.ClientSessions, opt => opt.Ignore());

        // Film mapping
        CreateMap<FilmEntity, Film>()
            .ConstructUsing(src => Film.CreateFromDatabase(src.Id, src.Title, src.Description, src.Rate, src.Poster))
            .ReverseMap()
            .ForMember(dest => dest.Sessions, opt => opt.Ignore());

        // Hall mapping
        CreateMap<HallEntity, Hall>()
            .ConstructUsing(src => Hall.CreateFromDatabase(src.Id, src.NumberOfSeats))
            .ReverseMap()
            .ForMember(dest => dest.Sessions, opt => opt.Ignore());

        // Session mapping
        CreateMap<SessionEntity, Session>()
            .ConstructUsing((src, context) =>
            {
                var film = context.Mapper.Map<Film>(src.Film);
                var hall = context.Mapper.Map<Hall>(src.Hall);
                return Session.CreateFromDatabase(src.Id, src.FilmId, src.HallId, src.SessionTime, film, hall);
            })
            .ReverseMap()
            .ForMember(dest => dest.ClientSessions, opt => opt.Ignore())
            .ForMember(dest => dest.Film, opt => opt.Ignore())
            .ForMember(dest => dest.Hall, opt => opt.Ignore());

        // ClientSession mapping
        CreateMap<ClientSessionEntity, ClientSession>()
            .ConstructUsing((src, context) =>
            {
                var client = context.Mapper.Map<Client>(src.Client);
                var session = context.Mapper.Map<Session>(src.Session);
                return ClientSession.CreateFromDatabase(src.Id, src.ClientId, src.SessionId, client, session);
            })
            .ReverseMap()
            .ForMember(dest => dest.Client, opt => opt.Ignore())
            .ForMember(dest => dest.Session, opt => opt.Ignore());
    }
}