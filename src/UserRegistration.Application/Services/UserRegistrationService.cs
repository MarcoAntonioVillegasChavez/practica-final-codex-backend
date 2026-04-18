using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Common;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Services;

public sealed class UserRegistrationService : IUserRegistrationService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _dateTimeProvider;

    public UserRegistrationService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<RegisterUserResponse> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var firstName = ValidationHelper.NormalizeRequired(request.FirstName, "El nombre es obligatorio.");
        var lastName = ValidationHelper.NormalizeRequired(request.LastName, "El apellido es obligatorio.");
        var email = ValidationHelper.NormalizeEmail(
            request.Email,
            "El correo electronico es obligatorio.",
            "El correo electronico no tiene un formato valido.");
        ValidationHelper.ValidatePassword(request.Password, allowEmpty: false);

        var normalizedEmail = email.ToUpperInvariant();

        if (await _userRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
        {
            throw new ValidationException("Ya existe un usuario registrado con ese correo electronico.");
        }

        var user = new User(
            Guid.NewGuid(),
            firstName,
            lastName,
            email,
            _passwordHasher.Hash(request.Password),
            _dateTimeProvider.UtcNow);

        await _userRepository.AddAsync(user, cancellationToken);

        return new RegisterUserResponse(user.Id, user.FullName, user.Email, user.CreatedAtUtc);
    }
}
