using System;

namespace Domain.Models;

public class Film
{
    public Guid Id { get; }
    public string Title { get; }
    public string Description { get; }
    public float Rate { get; }
    public byte[]? Poster { get; }
    public List<Session> Sessions { get; } = new();

    private Film(Guid id, string title, string description, float rate, byte[]? poster)
    {
        Id = id;
        Title = title;
        Description = description;
        Rate = rate;
        Poster = poster;
    }

    public static (Film? Film, string Error) Create(string title, string description, float rate, byte[]? poster = null)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 200)
            return (null, "Title must be between 1 and 200 characters");
        if (string.IsNullOrWhiteSpace(description) || description.Length > 1000)
            return (null, "Description must be between 1 and 1000 characters");
        if (rate < 0 || rate > 10)
            return (null, "Rate must be between 0 and 10");

        return (new Film(Guid.NewGuid(), title, description, rate, poster), string.Empty);
    }

    public static Film CreateFromDatabase(Guid id, string title, string description, float rate, byte[]? poster)
    {
        return new Film(id, title, description, rate, poster);
    }
}