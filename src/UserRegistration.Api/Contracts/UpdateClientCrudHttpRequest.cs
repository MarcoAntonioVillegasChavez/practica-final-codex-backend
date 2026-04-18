namespace UserRegistration.Api.Contracts;

public sealed record UpdateClientCrudHttpRequest(
    string FirstName,
    string LastName,
    string Email,
    string Phone);
