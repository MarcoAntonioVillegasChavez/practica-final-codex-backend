using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Application.Services;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Tests;

public sealed class PasswordRecoveryServiceTests
{
    [Fact]
    public async Task RequestAsync_ShouldReturnGenericMessageAndNotify_WhenEmailExists()
    {
        var repository = new FakeUserRepository
        {
            ExistingEmails = { "MARCO@EXAMPLE.COM" }
        };
        var notifier = new FakePasswordRecoveryNotifier();
        var service = new PasswordRecoveryService(repository, notifier);

        var response = await service.RequestAsync(
            new RequestPasswordRecoveryRequest("marco@example.com"),
            CancellationToken.None);

        Assert.Equal(
            "Si el correo existe en el sistema, recibiras instrucciones para recuperar la contrasena.",
            response.Message);
        Assert.Single(notifier.Emails);
        Assert.Equal("marco@example.com", notifier.Emails[0]);
    }

    [Fact]
    public async Task RequestAsync_ShouldReturnGenericMessageWithoutNotify_WhenEmailDoesNotExist()
    {
        var notifier = new FakePasswordRecoveryNotifier();
        var service = new PasswordRecoveryService(new FakeUserRepository(), notifier);

        var response = await service.RequestAsync(
            new RequestPasswordRecoveryRequest("unknown@example.com"),
            CancellationToken.None);

        Assert.Equal(
            "Si el correo existe en el sistema, recibiras instrucciones para recuperar la contrasena.",
            response.Message);
        Assert.Empty(notifier.Emails);
    }

    [Theory]
    [InlineData("", "El correo electronico es obligatorio.")]
    [InlineData("correo-invalido", "El correo electronico no tiene un formato valido.")]
    public async Task RequestAsync_ShouldValidateEmail(string email, string expectedMessage)
    {
        var service = new PasswordRecoveryService(
            new FakeUserRepository(),
            new FakePasswordRecoveryNotifier());

        var action = () => service.RequestAsync(
            new RequestPasswordRecoveryRequest(email),
            CancellationToken.None);

        var exception = await Assert.ThrowsAsync<ValidationException>(action);
        Assert.Equal(expectedMessage, exception.Message);
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public List<string> ExistingEmails { get; } = new();

        public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken) =>
            Task.FromResult(ExistingEmails.Contains(normalizedEmail));

        public Task AddAsync(User user, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task<IReadOnlyCollection<User>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<User>>(Array.Empty<User>());

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult<User?>(null);

        public Task UpdateAsync(User user, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task DeleteAsync(Guid id, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakePasswordRecoveryNotifier : IPasswordRecoveryNotifier
    {
        public List<string> Emails { get; } = new();

        public Task SendAsync(string email, CancellationToken cancellationToken)
        {
            Emails.Add(email);
            return Task.CompletedTask;
        }
    }
}
