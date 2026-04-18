using UserRegistration.Application.Contracts;

namespace UserRegistration.Application.Abstractions;

public interface IAuthenticationService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}
