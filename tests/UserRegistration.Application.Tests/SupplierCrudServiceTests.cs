using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Application.Services;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Tests;

public sealed class SupplierCrudServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldPersistSupplier()
    {
        var repository = new FakeSupplierRepository();
        var service = new SupplierCrudService(repository, new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var response = await service.CreateAsync(
            new CreateSupplierCrudRequest("ACME", "Luis Soto", "luis@acme.com", "5551111111"),
            CancellationToken.None);

        Assert.Equal("ACME", response.CompanyName);
        Assert.Single(repository.Suppliers);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifySupplier()
    {
        var supplier = new Supplier(Guid.NewGuid(), "ACME", "Luis Soto", "luis@acme.com", "5551111111", DateTimeOffset.UtcNow);
        var repository = new FakeSupplierRepository(supplier);
        var service = new SupplierCrudService(repository, new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var response = await service.UpdateAsync(
            supplier.Id,
            new UpdateSupplierCrudRequest("ACME Corp", "Luis Soto", "luis@acme.com", "5552222222"),
            CancellationToken.None);

        Assert.Equal("ACME Corp", response.CompanyName);
        Assert.Equal("5552222222", repository.Suppliers[0].Phone);
    }

    [Fact]
    public async Task CreateAsync_ShouldFail_WhenEmailAlreadyExists()
    {
        var supplier = new Supplier(Guid.NewGuid(), "ACME", "Luis Soto", "luis@acme.com", "5551111111", DateTimeOffset.UtcNow);
        var repository = new FakeSupplierRepository(supplier);
        var service = new SupplierCrudService(repository, new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var action = () => service.CreateAsync(
            new CreateSupplierCrudRequest("Otra", "Maria", "luis@acme.com", "5553333333"),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<ValidationException>(action);
        Assert.Equal("Ya existe un proveedor registrado con ese correo electronico.", exception.Message);
    }

    private sealed class FakeSupplierRepository : ISupplierRepository
    {
        public FakeSupplierRepository(params Supplier[] suppliers)
        {
            Suppliers.AddRange(suppliers);
        }

        public List<Supplier> Suppliers { get; } = new();

        public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken) =>
            Task.FromResult(Suppliers.Any(supplier => supplier.Email.ToUpperInvariant() == normalizedEmail));

        public Task AddAsync(Supplier supplier, CancellationToken cancellationToken)
        {
            Suppliers.Add(supplier);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyCollection<Supplier>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<Supplier>>(Suppliers.ToArray());

        public Task<Supplier?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Suppliers.SingleOrDefault(supplier => supplier.Id == id));

        public Task UpdateAsync(Supplier supplier, CancellationToken cancellationToken)
        {
            var index = Suppliers.FindIndex(existingSupplier => existingSupplier.Id == supplier.Id);
            Suppliers[index] = supplier;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            Suppliers.RemoveAll(supplier => supplier.Id == id);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeDateTimeProvider : IDateTimeProvider
    {
        public FakeDateTimeProvider(DateTimeOffset utcNow)
        {
            UtcNow = utcNow;
        }

        public DateTimeOffset UtcNow { get; }
    }
}
