using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<ClientEntity> Clients { get; set; }
    public DbSet<ClientSessionEntity> ClientSessions { get; set; }
    public DbSet<FilmEntity> Films { get; set; }
    public DbSet<HallEntity> Halls { get; set; }
    public DbSet<SessionEntity> Sessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ClientSessionEntity configuration
        modelBuilder.Entity<ClientSessionEntity>()
            .HasKey(cs => cs.Id);

        modelBuilder.Entity<ClientSessionEntity>()
            .HasIndex(cs => new { cs.ClientId, cs.SessionId })
            .IsUnique();

        modelBuilder.Entity<ClientSessionEntity>()
            .HasOne(cs => cs.Client)
            .WithMany(c => c.ClientSessions)
            .HasForeignKey(c => c.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ClientSessionEntity>()
            .HasOne(cs => cs.Session)
            .WithMany(s => s.ClientSessions)
            .HasForeignKey(s => s.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        // SessionEntity configuration
        modelBuilder.Entity<SessionEntity>()
            .HasOne(s => s.Film)
            .WithMany(f => f.Sessions)
            .HasForeignKey(s => s.FilmId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SessionEntity>()
            .HasOne(s => s.Hall)
            .WithMany(h => h.Sessions)
            .HasForeignKey(s => s.HallId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure decimal precision if needed
        modelBuilder.Entity<FilmEntity>()
            .Property(f => f.Rate)
            .HasPrecision(3, 1);
    }
}