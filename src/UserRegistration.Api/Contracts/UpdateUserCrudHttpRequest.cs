namespace UserRegistration.Api.Contracts;

public sealed record UpdateUserCrudHttpRequest(
    string FirstName,
    string LastName,
    string Email,
    string? Password);
