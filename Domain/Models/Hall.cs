using System;

namespace Domain.Models;

public class Hall
{
    public Guid Id { get; }
    public int NumberOfSeats { get; }
    public List<Session> Sessions { get; } = new();

    private Hall(Guid id, int numberOfSeats)
    {
        Id = id;
        NumberOfSeats = numberOfSeats;
    }

    public static (Hall? Hall, string Error) Create(int numberOfSeats)
    {
        if (numberOfSeats <= 0)
            return (null, "Number of seats must be greater than 0");
        if (numberOfSeats > 1000)
            return (null, "Number of seats cannot exceed 1000");

        return (new Hall(Guid.NewGuid(), numberOfSeats), string.Empty);
    }

    public static Hall CreateFromDatabase(Guid id, int numberOfSeats)
    {
        return new Hall(id, numberOfSeats);
    }
}