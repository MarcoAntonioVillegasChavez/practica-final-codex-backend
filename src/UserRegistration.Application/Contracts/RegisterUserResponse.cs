namespace UserRegistration.Application.Contracts;

public sealed record RegisterUserResponse(
    Guid Id,
    string FullName,
    string Email,
    DateTimeOffset CreatedAtUtc);
