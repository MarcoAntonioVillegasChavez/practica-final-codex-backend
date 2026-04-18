using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Common;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Services;

public sealed class SupplierCrudService : ISupplierCrudService
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public SupplierCrudService(ISupplierRepository supplierRepository, IDateTimeProvider dateTimeProvider)
    {
        _supplierRepository = supplierRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IReadOnlyCollection<SupplierCrudResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var suppliers = await _supplierRepository.GetAllAsync(cancellationToken);
        return suppliers.OrderByDescending(supplier => supplier.CreatedAtUtc).Select(Map).ToArray();
    }

    public async Task<SupplierCrudResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("El proveedor no existe.");

        return Map(supplier);
    }

    public async Task<SupplierCrudResponse> CreateAsync(CreateSupplierCrudRequest request, CancellationToken cancellationToken)
    {
        var supplier = await BuildSupplierAsync(
            Guid.NewGuid(),
            request.CompanyName,
            request.ContactName,
            request.Email,
            request.Phone,
            _dateTimeProvider.UtcNow,
            null,
            cancellationToken);

        await _supplierRepository.AddAsync(supplier, cancellationToken);
        return Map(supplier);
    }

    public async Task<SupplierCrudResponse> UpdateAsync(Guid id, UpdateSupplierCrudRequest request, CancellationToken cancellationToken)
    {
        var currentSupplier = await _supplierRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("El proveedor no existe.");

        var updatedSupplier = await BuildSupplierAsync(
            currentSupplier.Id,
            request.CompanyName,
            request.ContactName,
            request.Email,
            request.Phone,
            currentSupplier.CreatedAtUtc,
            currentSupplier.Email,
            cancellationToken);

        await _supplierRepository.UpdateAsync(updatedSupplier, cancellationToken);
        return Map(updatedSupplier);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        _supplierRepository.DeleteAsync(id, cancellationToken);

    private async Task<Supplier> BuildSupplierAsync(
        Guid id,
        string companyNameValue,
        string contactNameValue,
        string emailValue,
        string phoneValue,
        DateTimeOffset createdAtUtc,
        string? currentEmail,
        CancellationToken cancellationToken)
    {
        var companyName = ValidationHelper.NormalizeRequired(companyNameValue, "La empresa del proveedor es obligatoria.");
        var contactName = ValidationHelper.NormalizeRequired(contactNameValue, "El contacto del proveedor es obligatorio.");
        var email = ValidationHelper.NormalizeEmail(
            emailValue,
            "El correo del proveedor es obligatorio.",
            "El correo del proveedor no tiene un formato valido.");
        var phone = ValidationHelper.NormalizeRequired(phoneValue, "El telefono del proveedor es obligatorio.");

        if (!string.Equals(currentEmail, email, StringComparison.OrdinalIgnoreCase) &&
            await _supplierRepository.EmailExistsAsync(email.ToUpperInvariant(), cancellationToken))
        {
            throw new ValidationException("Ya existe un proveedor registrado con ese correo electronico.");
        }

        return new Supplier(id, companyName, contactName, email, phone, createdAtUtc);
    }

    private static SupplierCrudResponse Map(Supplier supplier) =>
        new(supplier.Id, supplier.CompanyName, supplier.ContactName, supplier.Email, supplier.Phone, supplier.CreatedAtUtc);
}
