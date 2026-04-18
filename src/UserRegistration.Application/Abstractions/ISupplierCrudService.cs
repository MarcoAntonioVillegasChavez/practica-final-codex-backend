using UserRegistration.Application.Contracts;

namespace UserRegistration.Application.Abstractions;

public interface ISupplierCrudService
{
    Task<IReadOnlyCollection<SupplierCrudResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<SupplierCrudResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<SupplierCrudResponse> CreateAsync(CreateSupplierCrudRequest request, CancellationToken cancellationToken);
    Task<SupplierCrudResponse> UpdateAsync(Guid id, UpdateSupplierCrudRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
