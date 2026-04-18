using Microsoft.EntityFrameworkCore;
using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Exceptions;
using UserRegistration.Domain.Entities;
using UserRegistration.Infrastructure.Persistence;

namespace UserRegistration.Infrastructure.Repositories;

public sealed class EfSupplierRepository : ISupplierRepository
{
    private readonly ApplicationDbContext _dbContext;

    public EfSupplierRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken) =>
        _dbContext.Suppliers.AnyAsync(
            supplier => supplier.Email.ToUpper() == normalizedEmail,
            cancellationToken);

    public async Task AddAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        _dbContext.Suppliers.Add(supplier);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Supplier>> GetAllAsync(CancellationToken cancellationToken) =>
        await _dbContext.Suppliers
            .AsNoTracking()
            .OrderByDescending(supplier => supplier.CreatedAtUtc)
            .ToArrayAsync(cancellationToken);

    public Task<Supplier?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _dbContext.Suppliers.AsNoTracking().SingleOrDefaultAsync(supplier => supplier.Id == id, cancellationToken);

    public async Task UpdateAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Suppliers.AnyAsync(currentSupplier => currentSupplier.Id == supplier.Id, cancellationToken);

        if (!exists)
        {
            throw new NotFoundException("El proveedor no existe.");
        }

        _dbContext.Suppliers.Update(supplier);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var affectedRows = await _dbContext.Suppliers
            .Where(supplier => supplier.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (affectedRows == 0)
        {
            throw new NotFoundException("El proveedor no existe.");
        }
    }
}
