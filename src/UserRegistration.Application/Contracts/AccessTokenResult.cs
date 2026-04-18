namespace UserRegistration.Application.Contracts;

public sealed record AccessTokenResult(
    string Token,
    DateTimeOffset ExpiresAtUtc);
