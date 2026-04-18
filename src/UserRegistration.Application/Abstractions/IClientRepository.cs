using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Abstractions;

public interface IClientRepository
{
    Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken);
    Task AddAsync(Client client, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Client>> GetAllAsync(CancellationToken cancellationToken);
    Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task UpdateAsync(Client client, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
