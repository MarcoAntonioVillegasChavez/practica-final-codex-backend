namespace UserRegistration.Api.Contracts;

public sealed record CreateUserCrudHttpRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password);
