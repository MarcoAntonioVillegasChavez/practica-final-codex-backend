namespace UserRegistration.Api.Contracts;

public sealed record RegisterUserHttpRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password);
