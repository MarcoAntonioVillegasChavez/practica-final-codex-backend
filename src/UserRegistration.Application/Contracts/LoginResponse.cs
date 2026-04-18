namespace UserRegistration.Application.Contracts;

public sealed record LoginResponse(
    Guid Id,
    string FullName,
    string Email,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string Message);
