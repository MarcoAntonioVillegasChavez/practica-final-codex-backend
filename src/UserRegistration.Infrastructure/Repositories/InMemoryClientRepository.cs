using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Exceptions;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Infrastructure.Repositories;

public sealed class InMemoryClientRepository : IClientRepository
{
    private static readonly Dictionary<Guid, Client> ClientsById = new();
    private static readonly Dictionary<string, Guid> ClientIdsByEmail = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Lock SyncLock = new();

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            return Task.FromResult(ClientIdsByEmail.ContainsKey(normalizedEmail));
        }
    }

    public Task AddAsync(Client client, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            var normalizedEmail = client.Email.ToUpperInvariant();

            if (ClientIdsByEmail.ContainsKey(normalizedEmail))
            {
                throw new InvalidOperationException("No fue posible persistir el cliente porque el correo ya existe.");
            }

            ClientsById[client.Id] = client;
            ClientIdsByEmail[normalizedEmail] = client.Id;
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<Client>> GetAllAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            return Task.FromResult<IReadOnlyCollection<Client>>(ClientsById.Values.ToArray());
        }
    }

    public Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            ClientsById.TryGetValue(id, out var client);
            return Task.FromResult(client);
        }
    }

    public Task UpdateAsync(Client client, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            if (!ClientsById.TryGetValue(client.Id, out var currentClient))
            {
                throw new NotFoundException("El cliente no existe.");
            }

            var normalizedEmail = client.Email.ToUpperInvariant();

            if (ClientIdsByEmail.TryGetValue(normalizedEmail, out var existingId) && existingId != client.Id)
            {
                throw new InvalidOperationException("No fue posible actualizar el cliente porque el correo ya existe.");
            }

            ClientIdsByEmail.Remove(currentClient.Email.ToUpperInvariant());
            ClientsById[client.Id] = client;
            ClientIdsByEmail[normalizedEmail] = client.Id;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            if (!ClientsById.Remove(id, out var removedClient))
            {
                throw new NotFoundException("El cliente no existe.");
            }

            ClientIdsByEmail.Remove(removedClient.Email.ToUpperInvariant());
        }

        return Task.CompletedTask;
    }
}
