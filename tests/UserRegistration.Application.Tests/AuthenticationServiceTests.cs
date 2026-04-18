using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Application.Services;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Tests;

public sealed class AuthenticationServiceTests
{
    [Fact]
    public async Task LoginAsync_ShouldReturnUser_WhenCredentialsAreValid()
    {
        var user = new User(
            Guid.NewGuid(),
            "Marco",
            "Villegas",
            "marco@example.com",
            "hashed::Password123",
            DateTimeOffset.UtcNow);
        var service = new AuthenticationService(
            new FakeUserRepository(user),
            new FakePasswordHasher(),
            new FakeTokenProvider());

        var response = await service.LoginAsync(
            new LoginRequest("marco@example.com", "Password123"),
            CancellationToken.None);

        Assert.Equal(user.Id, response.Id);
        Assert.Equal("Marco Villegas", response.FullName);
        Assert.Equal("fake-jwt-token", response.AccessToken);
    }

    [Fact]
    public async Task LoginAsync_ShouldFail_WhenPasswordIsInvalid()
    {
        var user = new User(
            Guid.NewGuid(),
            "Marco",
            "Villegas",
            "marco@example.com",
            "hashed::Password123",
            DateTimeOffset.UtcNow);
        var service = new AuthenticationService(
            new FakeUserRepository(user),
            new FakePasswordHasher(),
            new FakeTokenProvider());

        var action = () => service.LoginAsync(
            new LoginRequest("marco@example.com", "Password999"),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<ValidationException>(action);
        Assert.Equal("Las credenciales no son validas.", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_ShouldFail_WhenUserDoesNotExist()
    {
        var service = new AuthenticationService(
            new FakeUserRepository(),
            new FakePasswordHasher(),
            new FakeTokenProvider());

        var action = () => service.LoginAsync(
            new LoginRequest("missing@example.com", "Password123"),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<ValidationException>(action);
        Assert.Equal("Las credenciales no son validas.", exception.Message);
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

        public Task AddAsync(User user, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task<IReadOnlyCollection<User>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<User>>(Users.ToArray());

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Users.SingleOrDefault(user => user.Id == id));

        public Task UpdateAsync(User user, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task DeleteAsync(Guid id, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => $"hashed::{password}";

        public bool Verify(string password, string passwordHash) => passwordHash == $"hashed::{password}";
    }

    private sealed class FakeTokenProvider : ITokenProvider
    {
        public AccessTokenResult Create(User user) =>
            new("fake-jwt-token", DateTimeOffset.UtcNow.AddHours(2));
    }
}
