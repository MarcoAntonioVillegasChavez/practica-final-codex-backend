using UserRegistration.Application.Contracts;

namespace UserRegistration.Application.Abstractions;

public interface IUserRegistrationService
{
    Task<RegisterUserResponse> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken);
}
