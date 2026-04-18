namespace UserRegistration.Domain.Entities;

public sealed class Client
{
    public Guid Id { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public string Email { get; }
    public string Phone { get; }
    public DateTimeOffset CreatedAtUtc { get; }

    public string FullName => $"{FirstName} {LastName}";

    public Client(
        Guid id,
        string firstName,
        string lastName,
        string email,
        string phone,
        DateTimeOffset createdAtUtc)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        CreatedAtUtc = createdAtUtc;
    }
}
