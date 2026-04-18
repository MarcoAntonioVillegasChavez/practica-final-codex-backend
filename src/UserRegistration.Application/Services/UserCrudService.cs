using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Common;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Services;

public sealed class UserCrudService : IUserCrudService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _dateTimeProvider;

    public UserCrudService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IReadOnlyCollection<UserCrudResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return users.OrderByDescending(user => user.CreatedAtUtc).Select(Map).ToArray();
    }

    public async Task<UserCrudResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("El usuario no existe.");

        return Map(user);
    }

    public async Task<UserCrudResponse> CreateAsync(CreateUserCrudRequest request, CancellationToken cancellationToken)
    {
        var firstName = ValidationHelper.NormalizeRequired(request.FirstName, "El nombre es obligatorio.");
        var lastName = ValidationHelper.NormalizeRequired(request.LastName, "El apellido es obligatorio.");
        var email = ValidationHelper.NormalizeEmail(
            request.Email,
            "El correo electronico es obligatorio.",
            "El correo electronico no tiene un formato valido.");
        ValidationHelper.ValidatePassword(request.Password, allowEmpty: false);

        if (await _userRepository.EmailExistsAsync(email.ToUpperInvariant(), cancellationToken))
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

        return Map(user);
    }

    public async Task<UserCrudResponse> UpdateAsync(Guid id, UpdateUserCrudRequest request, CancellationToken cancellationToken)
    {
        var currentUser = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("El usuario no existe.");

        var firstName = ValidationHelper.NormalizeRequired(request.FirstName, "El nombre es obligatorio.");
        var lastName = ValidationHelper.NormalizeRequired(request.LastName, "El apellido es obligatorio.");
        var email = ValidationHelper.NormalizeEmail(
            request.Email,
            "El correo electronico es obligatorio.",
            "El correo electronico no tiene un formato valido.");
        ValidationHelper.ValidatePassword(request.Password ?? string.Empty, allowEmpty: true);

        if (!string.Equals(currentUser.Email, email, StringComparison.OrdinalIgnoreCase) &&
            await _userRepository.EmailExistsAsync(email.ToUpperInvariant(), cancellationToken))
        {
            throw new ValidationException("Ya existe un usuario registrado con ese correo electronico.");
        }

        var updatedUser = new User(
            currentUser.Id,
            firstName,
            lastName,
            email,
            string.IsNullOrWhiteSpace(request.Password)
                ? currentUser.PasswordHash
                : _passwordHasher.Hash(request.Password),
            currentUser.CreatedAtUtc);

        await _userRepository.UpdateAsync(updatedUser, cancellationToken);

        return Map(updatedUser);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        _userRepository.DeleteAsync(id, cancellationToken);

    private static UserCrudResponse Map(User user) =>
        new(user.Id, user.FirstName, user.LastName, user.FullName, user.Email, user.CreatedAtUtc);
}
