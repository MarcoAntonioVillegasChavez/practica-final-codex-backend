namespace UserRegistration.Application.Contracts;

public sealed record CreateClientCrudRequest(
    string FirstName,
    string LastName,
    string Email,
    string Phone);
