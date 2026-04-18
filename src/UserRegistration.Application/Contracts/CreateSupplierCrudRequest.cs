namespace UserRegistration.Application.Contracts;

public sealed record CreateSupplierCrudRequest(
    string CompanyName,
    string ContactName,
    string Email,
    string Phone);
