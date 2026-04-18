namespace UserRegistration.Domain.Entities;

public sealed class Supplier
{
    public Guid Id { get; }
    public string CompanyName { get; }
    public string ContactName { get; }
    public string Email { get; }
    public string Phone { get; }
    public DateTimeOffset CreatedAtUtc { get; }

    public Supplier(
        Guid id,
        string companyName,
        string contactName,
        string email,
        string phone,
        DateTimeOffset createdAtUtc)
    {
        Id = id;
        CompanyName = companyName;
        ContactName = contactName;
        Email = email;
        Phone = phone;
        CreatedAtUtc = createdAtUtc;
    }
}
