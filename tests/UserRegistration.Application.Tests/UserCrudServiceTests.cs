using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Application.Services;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Tests;

public sealed class UserCrudServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldPersistUser_WhenRequestIsValid()
    {
        var repository = new FakeUserRepository();
        var service = new UserCrudService(
            repository,
            new FakePasswordHasher(),
            new FakeDateTimeProvider(new DateTimeOffset(2026, 04, 16, 0, 0, 0, TimeSpan.Zero)));

        var response = await service.CreateAsync(
            new CreateUserCrudRequest("Marco", "Villegas", "marco@example.com", "Password123"),
            CancellationToken.None);

        Assert.Equal("Marco Villegas", response.FullName);
        Assert.Single(repository.Users);
        Assert.Equal("hashed::Password123", repository.Users[0].PasswordHash);
    }

    [Fact]
    public async Task UpdateAsync_ShouldKeepPassword_WhenPasswordIsEmpty()
    {
        var existingUser = new User(Guid.NewGuid(), "Marco", "Villegas", "marco@example.com", "existing-hash", DateTimeOffset.UtcNow);
        var repository = new FakeUserRepository(existingUser);
        var service = new UserCrudService(repository, new FakePasswordHasher(), new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var response = await service.UpdateAsync(
            existingUser.Id,
            new UpdateUserCrudRequest("Marco", "Rivera", "marco@example.com", string.Empty),
            CancellationToken.None);

        Assert.Equal("Marco Rivera", response.FullName);
        Assert.Equal("existing-hash", repository.Users[0].PasswordHash);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveExistingUser()
    {
        var existingUser = new User(Guid.NewGuid(), "Marco", "Villegas", "marco@example.com", "existing-hash", DateTimeOffset.UtcNow);
        var repository = new FakeUserRepository(existingUser);
        var service = new UserCrudService(repository, new FakePasswordHasher(), new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        await service.DeleteAsync(existingUser.Id, CancellationToken.None);

        Assert.Empty(repository.Users);
    }

    [Fact]
    public async Task CreateAsync_ShouldFail_WhenEmailAlreadyExists()
    {
        var existingUser = new User(Guid.NewGuid(), "Marco", "Villegas", "marco@example.com", "existing-hash", DateTimeOffset.UtcNow);
        var repository = new FakeUserRepository(existingUser);
        var service = new UserCrudService(repository, new FakePasswordHasher(), new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var action = () => service.CreateAsync(
            new CreateUserCrudRequest("Otro", "Usuario", "marco@example.com", "Password123"),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<ValidationException>(action);
        Assert.Equal("Ya existe un usuario registrado con ese correo electronico.", exception.Message);
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public FakeUserRepository(params User[] users)
        {
            Users.AddRange(users);
        }

        public List<User> Users { get; } = new();

        public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken) =>
            Task.FromResult(Users.Any(user => user.Email.ToUpperInvariant() == normalizedEmail));

        public Task AddAsync(User user, CancellationToken cancellationToken)
        {
            Users.Add(user);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyCollection<User>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<User>>(Users.ToArray());

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Users.SingleOrDefault(user => user.Id == id));

        public Task UpdateAsync(User user, CancellationToken cancellationToken)
        {
            var index = Users.FindIndex(existingUser => existingUser.Id == user.Id);
            Users[index] = user;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            Users.RemoveAll(user => user.Id == id);
            return Task.CompletedTask;
        }
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => $"hashed::{password}";

        public bool Verify(string password, string passwordHash) => passwordHash == $"hashed::{password}";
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
