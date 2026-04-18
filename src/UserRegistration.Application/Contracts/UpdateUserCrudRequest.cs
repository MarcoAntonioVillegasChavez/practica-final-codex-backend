namespace UserRegistration.Application.Contracts;

public sealed record UpdateUserCrudRequest(
    string FirstName,
    string LastName,
    string Email,
    string? Password);
