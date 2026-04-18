using Microsoft.Extensions.Logging;
using UserRegistration.Application.Abstractions;

namespace UserRegistration.Infrastructure.Notifications;

public sealed class LoggingPasswordRecoveryNotifier : IPasswordRecoveryNotifier
{
    private readonly ILogger<LoggingPasswordRecoveryNotifier> _logger;

    public LoggingPasswordRecoveryNotifier(ILogger<LoggingPasswordRecoveryNotifier> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(string email, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _logger.LogInformation(
            "Password recovery requested for account {MaskedEmail}",
            MaskEmail(email));

        return Task.CompletedTask;
    }

    private static string MaskEmail(string email)
    {
        var parts = email.Split('@');
        var localPart = parts[0];
        var domain = parts.Length > 1 ? parts[1] : string.Empty;

        if (localPart.Length <= 2)
        {
            return $"***@{domain}";
        }

        return $"{localPart[..1]}***{localPart[^1]}@{domain}";
    }
}
