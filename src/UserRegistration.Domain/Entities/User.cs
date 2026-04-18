namespace UserRegistration.Domain.Entities;

public sealed class User
{
    public Guid Id { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public string Email { get; }
    public string PasswordHash { get; }
    public DateTimeOffset CreatedAtUtc { get; }

    public string FullName => $"{FirstName} {LastName}";

    public User(
        Guid id,
        string firstName,
        string lastName,
        string email,
        string passwordHash,
        DateTimeOffset createdAtUtc)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        CreatedAtUtc = createdAtUtc;
    }
}
