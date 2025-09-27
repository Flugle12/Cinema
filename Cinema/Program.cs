using Data;
using Data.Repository;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Cinema API",
        Version = "v1",
        Description = "API for managing cinema operations with PostgreSQL",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Cinema Administration",
            Email = "admin@cinema.com"
        }
    });
});

// Add PostgreSQL DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IFilmRepository, FilmRepository>();
builder.Services.AddScoped<IHallRepository, HallRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IClientSessionRepository, ClientSessionRepository>();

// Register services
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IFilmService, FilmService>();
builder.Services.AddScoped<IHallService, HallService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IClientSessionService, ClientSessionService>();

// AutoMapper
builder.Services.AddAutoMapper(
    typeof(Data.Mapper.DataProfile).Assembly,  // Data layer profiles
    typeof(Program).Assembly                   // Current project profiles
);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("http://127.0.0.1:5500") // фронтенд
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cinema API V1");
        c.RoutePrefix = "swagger";
    });

    app.UseDeveloperExceptionPage();
}

// Для локальной разработки можно временно закомментировать HTTPS редирект
// app.UseHttpsRedirection();

app.UseRouting();             // 🟢 Важно: UseRouting до UseCors
app.UseCors("AllowAll");      // 🟢 CORS должен быть здесь
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/", () => "Cinema API is running! Visit /swagger for API documentation.");
app.MapGet("/health", () => Results.Json(new
{
    status = "Healthy",
    timestamp = DateTime.UtcNow,
    database = "PostgreSQL"
}));

// Initialize database and apply migrations
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        // Apply pending migrations
        await context.Database.MigrateAsync();

        // Seed initial data
        await SeedData.Initialize(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while initializing the database.");
    }
}

app.Run();

// Seed data class
public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Add initial seed data here
        if (!context.Halls.Any())
        {
            var halls = new[]
            {
                new Data.Entities.HallEntity { Id = Guid.NewGuid(), NumberOfSeats = 50 },
                new Data.Entities.HallEntity { Id = Guid.NewGuid(), NumberOfSeats = 100 },
                new Data.Entities.HallEntity { Id = Guid.NewGuid(), NumberOfSeats = 150 }
            };

            context.Halls.AddRange(halls);
            await context.SaveChangesAsync();
        }

        if (!context.Films.Any())
        {
            var films = new[]
            {
                new Data.Entities.FilmEntity
                {
                    Id = Guid.NewGuid(),
                    Title = "Inception",
                    Description = "A thief who steals corporate secrets through dream-sharing technology",
                    Rate = 8.8f
                },
                new Data.Entities.FilmEntity
                {
                    Id = Guid.NewGuid(),
                    Title = "The Matrix",
                    Description = "A computer hacker learns from mysterious rebels about the true nature of his reality",
                    Rate = 8.7f
                }
            };

            context.Films.AddRange(films);
            await context.SaveChangesAsync();
        }
    }
}
