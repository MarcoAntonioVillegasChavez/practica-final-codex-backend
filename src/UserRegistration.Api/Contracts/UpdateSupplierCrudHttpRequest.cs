namespace UserRegistration.Api.Contracts;

public sealed record UpdateSupplierCrudHttpRequest(
    string CompanyName,
    string ContactName,
    string Email,
    string Phone);
