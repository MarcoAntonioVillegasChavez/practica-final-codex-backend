using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UserRegistration.Application.Abstractions;
using UserRegistration.Infrastructure.Notifications;
using UserRegistration.Infrastructure.Persistence;
using UserRegistration.Infrastructure.Repositories;
using UserRegistration.Infrastructure.Security;
using UserRegistration.Infrastructure.Time;

namespace UserRegistration.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PostgreSql")
            ?? throw new InvalidOperationException("La cadena de conexion 'PostgreSql' es obligatoria.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddScoped<IClientRepository, EfClientRepository>();
        services.AddScoped<ISupplierRepository, EfSupplierRepository>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddScoped<ITokenProvider, JwtTokenProvider>();
        services.AddScoped<IPasswordRecoveryNotifier, LoggingPasswordRecoveryNotifier>();
        return services;
    }
}
