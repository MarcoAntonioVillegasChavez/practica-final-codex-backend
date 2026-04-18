namespace UserRegistration.Application.Contracts;

public sealed record UpdateClientCrudRequest(
    string FirstName,
    string LastName,
    string Email,
    string Phone);
