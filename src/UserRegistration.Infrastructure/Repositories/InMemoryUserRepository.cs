using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Exceptions;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Infrastructure.Repositories;

public sealed class InMemoryUserRepository : IUserRepository
{
    private static readonly Dictionary<Guid, User> UsersById = new();
    private static readonly Dictionary<string, Guid> UserIdsByEmail = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Lock SyncLock = new();

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            return Task.FromResult(UserIdsByEmail.ContainsKey(normalizedEmail));
        }
    }

    public Task AddAsync(User user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            var normalizedEmail = user.Email.ToUpperInvariant();

            if (UserIdsByEmail.ContainsKey(normalizedEmail))
            {
                throw new InvalidOperationException("No fue posible persistir el usuario porque el correo ya existe.");
            }

            UsersById[user.Id] = user;
            UserIdsByEmail[normalizedEmail] = user.Id;
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<User>> GetAllAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            return Task.FromResult<IReadOnlyCollection<User>>(UsersById.Values.ToArray());
        }
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            UsersById.TryGetValue(id, out var user);
            return Task.FromResult(user);
        }
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            if (!UsersById.TryGetValue(user.Id, out var currentUser))
            {
                throw new NotFoundException("El usuario no existe.");
            }

            var normalizedEmail = user.Email.ToUpperInvariant();

            if (UserIdsByEmail.TryGetValue(normalizedEmail, out var existingId) && existingId != user.Id)
            {
                throw new InvalidOperationException("No fue posible actualizar el usuario porque el correo ya existe.");
            }

            UserIdsByEmail.Remove(currentUser.Email.ToUpperInvariant());
            UsersById[user.Id] = user;
            UserIdsByEmail[normalizedEmail] = user.Id;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            if (!UsersById.Remove(id, out var removedUser))
            {
                throw new NotFoundException("El usuario no existe.");
            }

            UserIdsByEmail.Remove(removedUser.Email.ToUpperInvariant());
        }

        return Task.CompletedTask;
    }
}
