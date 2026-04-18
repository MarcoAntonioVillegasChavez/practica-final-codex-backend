using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Exceptions;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Infrastructure.Repositories;

public sealed class InMemorySupplierRepository : ISupplierRepository
{
    private static readonly Dictionary<Guid, Supplier> SuppliersById = new();
    private static readonly Dictionary<string, Guid> SupplierIdsByEmail = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Lock SyncLock = new();

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            return Task.FromResult(SupplierIdsByEmail.ContainsKey(normalizedEmail));
        }
    }

    public Task AddAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            var normalizedEmail = supplier.Email.ToUpperInvariant();

            if (SupplierIdsByEmail.ContainsKey(normalizedEmail))
            {
                throw new InvalidOperationException("No fue posible persistir el proveedor porque el correo ya existe.");
            }

            SuppliersById[supplier.Id] = supplier;
            SupplierIdsByEmail[normalizedEmail] = supplier.Id;
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<Supplier>> GetAllAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            return Task.FromResult<IReadOnlyCollection<Supplier>>(SuppliersById.Values.ToArray());
        }
    }

    public Task<Supplier?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            SuppliersById.TryGetValue(id, out var supplier);
            return Task.FromResult(supplier);
        }
    }

    public Task UpdateAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            if (!SuppliersById.TryGetValue(supplier.Id, out var currentSupplier))
            {
                throw new NotFoundException("El proveedor no existe.");
            }

            var normalizedEmail = supplier.Email.ToUpperInvariant();

            if (SupplierIdsByEmail.TryGetValue(normalizedEmail, out var existingId) && existingId != supplier.Id)
            {
                throw new InvalidOperationException("No fue posible actualizar el proveedor porque el correo ya existe.");
            }

            SupplierIdsByEmail.Remove(currentSupplier.Email.ToUpperInvariant());
            SuppliersById[supplier.Id] = supplier;
            SupplierIdsByEmail[normalizedEmail] = supplier.Id;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (SyncLock)
        {
            if (!SuppliersById.Remove(id, out var removedSupplier))
            {
                throw new NotFoundException("El proveedor no existe.");
            }

            SupplierIdsByEmail.Remove(removedSupplier.Email.ToUpperInvariant());
        }

        return Task.CompletedTask;
    }
}
