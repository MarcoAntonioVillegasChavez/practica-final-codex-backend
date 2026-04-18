using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Application.Services;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Tests;

public sealed class ClientCrudServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldPersistClient()
    {
        var repository = new FakeClientRepository();
        var service = new ClientCrudService(repository, new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var response = await service.CreateAsync(
            new CreateClientCrudRequest("Ana", "Lopez", "ana@example.com", "5551234567"),
            CancellationToken.None);

        Assert.Equal("Ana Lopez", response.FullName);
        Assert.Single(repository.Clients);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyClient()
    {
        var client = new Client(Guid.NewGuid(), "Ana", "Lopez", "ana@example.com", "5551234567", DateTimeOffset.UtcNow);
        var repository = new FakeClientRepository(client);
        var service = new ClientCrudService(repository, new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var response = await service.UpdateAsync(
            client.Id,
            new UpdateClientCrudRequest("Ana", "Perez", "ana@example.com", "5550000000"),
            CancellationToken.None);

        Assert.Equal("Ana Perez", response.FullName);
        Assert.Equal("5550000000", repository.Clients[0].Phone);
    }

    [Fact]
    public async Task CreateAsync_ShouldFail_WhenEmailAlreadyExists()
    {
        var client = new Client(Guid.NewGuid(), "Ana", "Lopez", "ana@example.com", "5551234567", DateTimeOffset.UtcNow);
        var repository = new FakeClientRepository(client);
        var service = new ClientCrudService(repository, new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var action = () => service.CreateAsync(
            new CreateClientCrudRequest("Otra", "Persona", "ana@example.com", "5558888888"),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<ValidationException>(action);
        Assert.Equal("Ya existe un cliente registrado con ese correo electronico.", exception.Message);
    }

    private sealed class FakeClientRepository : IClientRepository
    {
        public FakeClientRepository(params Client[] clients)
        {
            Clients.AddRange(clients);
        }

        public List<Client> Clients { get; } = new();

        public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken) =>
            Task.FromResult(Clients.Any(client => client.Email.ToUpperInvariant() == normalizedEmail));

        public Task AddAsync(Client client, CancellationToken cancellationToken)
        {
            Clients.Add(client);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyCollection<Client>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<Client>>(Clients.ToArray());

        public Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Clients.SingleOrDefault(client => client.Id == id));

        public Task UpdateAsync(Client client, CancellationToken cancellationToken)
        {
            var index = Clients.FindIndex(existingClient => existingClient.Id == client.Id);
            Clients[index] = client;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            Clients.RemoveAll(client => client.Id == id);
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
