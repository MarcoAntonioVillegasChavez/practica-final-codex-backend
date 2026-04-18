namespace UserRegistration.Api.Contracts;

public sealed record CreateSupplierCrudHttpRequest(
    string CompanyName,
    string ContactName,
    string Email,
    string Phone);
