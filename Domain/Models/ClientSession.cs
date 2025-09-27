using System;

namespace Domain.Models;

public class ClientSession
{
    public Guid Id { get; }
    public Guid ClientId { get; }
    public Guid SessionId { get; }
    public Client Client { get; }
    public Session Session { get; }

    internal ClientSession(Guid id, Guid clientId, Guid sessionId, Client client, Session session)
    {
        Id = id;
        ClientId = clientId;
        SessionId = sessionId;
        Client = client;
        Session = session;
    }

    public static (ClientSession? ClientSession, string Error) Create(Client client, Session session)
    {
        if (client == null)
            return (null, "Client cannot be null");
        if (session == null)
            return (null, "Session cannot be null");

        return (new ClientSession(Guid.NewGuid(), client.Id, session.Id, client, session), string.Empty);
    }

    public static ClientSession CreateFromDatabase(Guid id, Guid clientId, Guid sessionId, Client client, Session session)
    {
        return new ClientSession(id, clientId, sessionId, client, session);
    }
}