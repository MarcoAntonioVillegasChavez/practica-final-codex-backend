using Microsoft.EntityFrameworkCore;
using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Exceptions;
using UserRegistration.Domain.Entities;
using UserRegistration.Infrastructure.Persistence;

namespace UserRegistration.Infrastructure.Repositories;

public sealed class EfClientRepository : IClientRepository
{
    private readonly ApplicationDbContext _dbContext;

    public EfClientRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken) =>
        _dbContext.Clients.AnyAsync(
            client => client.Email.ToUpper() == normalizedEmail,
            cancellationToken);

    public async Task AddAsync(Client client, CancellationToken cancellationToken)
    {
        _dbContext.Clients.Add(client);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Client>> GetAllAsync(CancellationToken cancellationToken) =>
        await _dbContext.Clients
            .AsNoTracking()
            .OrderByDescending(client => client.CreatedAtUtc)
            .ToArrayAsync(cancellationToken);

    public Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _dbContext.Clients.AsNoTracking().SingleOrDefaultAsync(client => client.Id == id, cancellationToken);

    public async Task UpdateAsync(Client client, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Clients.AnyAsync(currentClient => currentClient.Id == client.Id, cancellationToken);

        if (!exists)
        {
            throw new NotFoundException("El cliente no existe.");
        }

        _dbContext.Clients.Update(client);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var affectedRows = await _dbContext.Clients
            .Where(client => client.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (affectedRows == 0)
        {
            throw new NotFoundException("El cliente no existe.");
        }
    }
}
