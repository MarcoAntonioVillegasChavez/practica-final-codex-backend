using UserRegistration.Application.Contracts;

namespace UserRegistration.Application.Abstractions;

public interface IUserCrudService
{
    Task<IReadOnlyCollection<UserCrudResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<UserCrudResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<UserCrudResponse> CreateAsync(CreateUserCrudRequest request, CancellationToken cancellationToken);
    Task<UserCrudResponse> UpdateAsync(Guid id, UpdateUserCrudRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
