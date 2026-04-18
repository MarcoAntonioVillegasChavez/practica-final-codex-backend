namespace UserRegistration.Application.Contracts;

public sealed record ClientCrudResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string Phone,
    DateTimeOffset CreatedAtUtc);
