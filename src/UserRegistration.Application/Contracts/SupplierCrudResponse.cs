namespace UserRegistration.Application.Contracts;

public sealed record SupplierCrudResponse(
    Guid Id,
    string CompanyName,
    string ContactName,
    string Email,
    string Phone,
    DateTimeOffset CreatedAtUtc);
