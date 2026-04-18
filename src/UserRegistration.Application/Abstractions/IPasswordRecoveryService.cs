using UserRegistration.Application.Contracts;

namespace UserRegistration.Application.Abstractions;

public interface IPasswordRecoveryService
{
    Task<RequestPasswordRecoveryResponse> RequestAsync(
        RequestPasswordRecoveryRequest request,
        CancellationToken cancellationToken);
}
