using System.Net.Mail;
using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;

namespace UserRegistration.Application.Services;

public sealed class PasswordRecoveryService : IPasswordRecoveryService
{
    private const string GenericMessage =
        "Si el correo existe en el sistema, recibiras instrucciones para recuperar la contrasena.";

    private readonly IUserRepository _userRepository;
    private readonly IPasswordRecoveryNotifier _passwordRecoveryNotifier;

    public PasswordRecoveryService(
        IUserRepository userRepository,
        IPasswordRecoveryNotifier passwordRecoveryNotifier)
    {
        _userRepository = userRepository;
        _passwordRecoveryNotifier = passwordRecoveryNotifier;
    }

    public async Task<RequestPasswordRecoveryResponse> RequestAsync(
        RequestPasswordRecoveryRequest request,
        CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Email);
        var normalizedEmail = email.ToUpperInvariant();

        if (await _userRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
        {
            await _passwordRecoveryNotifier.SendAsync(email, cancellationToken);
        }

        return new RequestPasswordRecoveryResponse(GenericMessage);
    }

    private static string NormalizeEmail(string value)
    {
        var normalizedValue = value?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedValue))
        {
            throw new ValidationException("El correo electronico es obligatorio.");
        }

        try
        {
            return new MailAddress(normalizedValue).Address.ToLowerInvariant();
        }
        catch (FormatException)
        {
            throw new ValidationException("El correo electronico no tiene un formato valido.");
        }
    }
}
