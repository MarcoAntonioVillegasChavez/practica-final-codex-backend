namespace UserRegistration.Application.Contracts;

public sealed record CreateUserCrudRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password);
