namespace UserRegistration.Api.Contracts;

public sealed record CreateClientCrudHttpRequest(
    string FirstName,
    string LastName,
    string Email,
    string Phone);
