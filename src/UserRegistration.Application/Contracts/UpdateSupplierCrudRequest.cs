namespace UserRegistration.Application.Contracts;

public sealed record UpdateSupplierCrudRequest(
    string CompanyName,
    string ContactName,
    string Email,
    string Phone);
