using Microsoft.EntityFrameworkCore;
using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Exceptions;
using UserRegistration.Domain.Entities;
using UserRegistration.Infrastructure.Persistence;

namespace UserRegistration.Infrastructure.Repositories;

public sealed class EfUserRepository : IUserRepository
{
    private readonly ApplicationDbContext _dbContext;

    public EfUserRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken) =>
        _dbContext.Users.AnyAsync(
            user => user.Email.ToUpper() == normalizedEmail,
            cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<User>> GetAllAsync(CancellationToken cancellationToken) =>
        await _dbContext.Users
            .AsNoTracking()
            .OrderByDescending(user => user.CreatedAtUtc)
            .ToArrayAsync(cancellationToken);

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _dbContext.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Id == id, cancellationToken);

    public async Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Users.AnyAsync(currentUser => currentUser.Id == user.Id, cancellationToken);

        if (!exists)
        {
            throw new NotFoundException("El usuario no existe.");
        }

        _dbContext.Users.Update(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var affectedRows = await _dbContext.Users
            .Where(user => user.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (affectedRows == 0)
        {
            throw new NotFoundException("El usuario no existe.");
        }
    }
}
