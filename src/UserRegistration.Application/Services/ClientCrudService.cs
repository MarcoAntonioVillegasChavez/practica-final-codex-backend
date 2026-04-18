using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Common;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Domain.Entities;

namespace UserRegistration.Application.Services;

public sealed class ClientCrudService : IClientCrudService
{
    private readonly IClientRepository _clientRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ClientCrudService(IClientRepository clientRepository, IDateTimeProvider dateTimeProvider)
    {
        _clientRepository = clientRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IReadOnlyCollection<ClientCrudResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var clients = await _clientRepository.GetAllAsync(cancellationToken);
        return clients.OrderByDescending(client => client.CreatedAtUtc).Select(Map).ToArray();
    }

    public async Task<ClientCrudResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var client = await _clientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("El cliente no existe.");

        return Map(client);
    }

    public async Task<ClientCrudResponse> CreateAsync(CreateClientCrudRequest request, CancellationToken cancellationToken)
    {
        var client = await BuildClientAsync(
            Guid.NewGuid(),
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone,
            _dateTimeProvider.UtcNow,
            null,
            cancellationToken);

        await _clientRepository.AddAsync(client, cancellationToken);
        return Map(client);
    }

    public async Task<ClientCrudResponse> UpdateAsync(Guid id, UpdateClientCrudRequest request, CancellationToken cancellationToken)
    {
        var currentClient = await _clientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("El cliente no existe.");

        var updatedClient = await BuildClientAsync(
            currentClient.Id,
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone,
            currentClient.CreatedAtUtc,
            currentClient.Email,
            cancellationToken);

        await _clientRepository.UpdateAsync(updatedClient, cancellationToken);
        return Map(updatedClient);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        _clientRepository.DeleteAsync(id, cancellationToken);

    private async Task<Client> BuildClientAsync(
        Guid id,
        string firstNameValue,
        string lastNameValue,
        string emailValue,
        string phoneValue,
        DateTimeOffset createdAtUtc,
        string? currentEmail,
        CancellationToken cancellationToken)
    {
        var firstName = ValidationHelper.NormalizeRequired(firstNameValue, "El nombre del cliente es obligatorio.");
        var lastName = ValidationHelper.NormalizeRequired(lastNameValue, "El apellido del cliente es obligatorio.");
        var email = ValidationHelper.NormalizeEmail(
            emailValue,
            "El correo del cliente es obligatorio.",
            "El correo del cliente no tiene un formato valido.");
        var phone = ValidationHelper.NormalizeRequired(phoneValue, "El telefono del cliente es obligatorio.");

        if (!string.Equals(currentEmail, email, StringComparison.OrdinalIgnoreCase) &&
            await _clientRepository.EmailExistsAsync(email.ToUpperInvariant(), cancellationToken))
        {
            throw new ValidationException("Ya existe un cliente registrado con ese correo electronico.");
        }

        return new Client(id, firstName, lastName, email, phone, createdAtUtc);
    }

    private static ClientCrudResponse Map(Client client) =>
        new(client.Id, client.FirstName, client.LastName, client.FullName, client.Email, client.Phone, client.CreatedAtUtc);
}
