namespace UserRegistration.Application.Abstractions;

public interface IPasswordRecoveryNotifier
{
    Task SendAsync(string email, CancellationToken cancellationToken);
}
