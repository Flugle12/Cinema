using System;

namespace Domain.Models;

public class Client
{
    public Guid Id { get; }
    public string Name { get; }
    public string Surname { get; }
    public int Age { get; }
    public string Phone { get; }
    public List<ClientSession> ClientSessions { get; } = new();

    private Client(Guid id, string name, string surname, int age, string phone)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Age = age;
        Phone = phone;
    }

    public static (Client? Client, string Error) Create(string name, string surname, int age, string phone)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 250)
            return (null, "Name must be between 1 and 250 characters");
        if (string.IsNullOrWhiteSpace(surname) || surname.Length > 250)
            return (null, "Surname must be between 1 and 250 characters");
        if (age < 0 || age > 150)
            return (null, "Age must be between 0 and 150");
        if (string.IsNullOrWhiteSpace(phone) || phone.Length < 5)
            return (null, "Phone must be at least 5 characters");

        return (new Client(Guid.NewGuid(), name, surname, age, phone), string.Empty);
    }

    public static Client CreateFromDatabase(Guid id, string name, string surname, int age, string phone)
    {
        return new Client(id, name, surname, age, phone);
    }
}