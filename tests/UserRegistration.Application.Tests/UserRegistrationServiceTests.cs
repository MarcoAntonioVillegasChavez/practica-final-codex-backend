using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Application.Services;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Tests;

public sealed class UserRegistrationServiceTests
{
    [Fact]
    public async Task RegisterAsync_ShouldCreateUser_WhenRequestIsValid()
    {
        var repository = new FakeUserRepository();
        var now = new DateTimeOffset(2026, 04, 16, 0, 0, 0, TimeSpan.Zero);
        var service = new UserRegistrationService(repository, new FakePasswordHasher(), new FakeDateTimeProvider(now));

        var response = await service.RegisterAsync(
            new RegisterUserRequest("Marco", "Villegas", "marco@example.com", "Password123"),
            CancellationToken.None);

        Assert.Equal("Marco Villegas", response.FullName);
        Assert.Equal("marco@example.com", response.Email);
        Assert.Equal(now, response.CreatedAtUtc);
        Assert.Single(repository.Users);
        Assert.Equal("hashed::Password123", repository.Users[0].PasswordHash);
    }

    [Fact]
    public async Task RegisterAsync_ShouldFail_WhenEmailAlreadyExists()
    {
        var repository = new FakeUserRepository
        {
            ExistingEmails = { "MARCO@EXAMPLE.COM" }
        };
        var service = new UserRegistrationService(repository, new FakePasswordHasher(), new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var action = () => service.RegisterAsync(
            new RegisterUserRequest("Marco", "Villegas", "marco@example.com", "Password123"),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<ValidationException>(action);
        Assert.Equal("Ya existe un usuario registrado con ese correo electronico.", exception.Message);
    }

    [Theory]
    [InlineData("", "Villegas", "marco@example.com", "Password123", "El nombre es obligatorio.")]
    [InlineData("Marco", "", "marco@example.com", "Password123", "El apellido es obligatorio.")]
    [InlineData("Marco", "Villegas", "", "Password123", "El correo electronico es obligatorio.")]
    [InlineData("Marco", "Villegas", "correo-invalido", "Password123", "El correo electronico no tiene un formato valido.")]
    [InlineData("Marco", "Villegas", "marco@example.com", "", "La contrasena es obligatoria.")]
    [InlineData("Marco", "Villegas", "marco@example.com", "1234567", "La contrasena debe tener al menos 8 caracteres.")]
    public async Task RegisterAsync_ShouldValidateRequestFields(
        string firstName,
        string lastName,
        string email,
        string password,
        string expectedMessage)
    {
        var service = new UserRegistrationService(
            new FakeUserRepository(),
            new FakePasswordHasher(),
            new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var action = () => service.RegisterAsync(
            new RegisterUserRequest(firstName, lastName, email, password),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<ValidationException>(action);
        Assert.Equal(expectedMessage, exception.Message);
    }

    [Fact]
    public async Task RegisterAsync_ShouldTrimAndNormalizeEmail_WhenRequestContainsWhitespace()
    {
        var repository = new FakeUserRepository();
        var service = new UserRegistrationService(
            repository,
            new FakePasswordHasher(),
            new FakeDateTimeProvider(DateTimeOffset.UtcNow));

        var response = await service.RegisterAsync(
            new RegisterUserRequest("  Marco  ", "  Villegas ", "  MARCO@Example.COM  ", "Password123"),
            CancellationToken.None);

        Assert.Equal("Marco Villegas", response.FullName);
        Assert.Equal("marco@example.com", response.Email);
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public List<string> ExistingEmails { get; } = new();
        public List<User> Users { get; } = new();

        public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken) =>
            Task.FromResult(ExistingEmails.Contains(normalizedEmail) || Users.Any(user => user.Email.ToUpperInvariant() == normalizedEmail));

        public Task AddAsync(User user, CancellationToken cancellationToken)
        {
            Users.Add(user);
            return Task.CompletedTask;
        }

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

    private sealed class FakeDateTimeProvider : IDateTimeProvider
    {
        public FakeDateTimeProvider(DateTimeOffset value)
        {
            UtcNow = value;
        }

        public DateTimeOffset UtcNow { get; }
    }
}
