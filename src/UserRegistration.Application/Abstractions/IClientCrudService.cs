using UserRegistration.Application.Contracts;

namespace UserRegistration.Application.Abstractions;

public interface IClientCrudService
{
    Task<IReadOnlyCollection<ClientCrudResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ClientCrudResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ClientCrudResponse> CreateAsync(CreateClientCrudRequest request, CancellationToken cancellationToken);
    Task<ClientCrudResponse> UpdateAsync(Guid id, UpdateClientCrudRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
