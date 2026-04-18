namespace UserRegistration.Application.Contracts;

public sealed record UserCrudResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    DateTimeOffset CreatedAtUtc);
