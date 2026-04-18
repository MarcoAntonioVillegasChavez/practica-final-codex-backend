using Microsoft.Extensions.DependencyInjection;
using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Services;

namespace UserRegistration.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserRegistrationService, UserRegistrationService>();
        services.AddScoped<IPasswordRecoveryService, PasswordRecoveryService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IUserCrudService, UserCrudService>();
        services.AddScoped<IClientCrudService, ClientCrudService>();
        services.AddScoped<ISupplierCrudService, SupplierCrudService>();
        return services;
    }
}
