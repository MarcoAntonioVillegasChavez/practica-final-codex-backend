using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Common;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;

namespace UserRegistration.Application.Services;

public sealed class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenProvider _tokenProvider;

    public AuthenticationService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenProvider tokenProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenProvider = tokenProvider;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = ValidationHelper.NormalizeEmail(
            request.Email,
            "El correo electronico es obligatorio.",
            "El correo electronico no tiene un formato valido.");
        ValidationHelper.ValidatePassword(request.Password, allowEmpty: false);

        var users = await _userRepository.GetAllAsync(cancellationToken);
        var user = users.SingleOrDefault(currentUser =>
            string.Equals(currentUser.Email, email, StringComparison.OrdinalIgnoreCase));

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new ValidationException("Las credenciales no son validas.");
        }

        var accessToken = _tokenProvider.Create(user);

        return new LoginResponse(
            user.Id,
            user.FullName,
            user.Email,
            accessToken.Token,
            accessToken.ExpiresAtUtc,
            "Inicio de sesion correcto.");
    }
}
