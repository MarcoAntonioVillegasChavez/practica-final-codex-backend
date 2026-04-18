using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UserRegistration.Api.Contracts;
using UserRegistration.Application;
using UserRegistration.Application.Abstractions;
using UserRegistration.Application.Contracts;
using UserRegistration.Application.Exceptions;
using UserRegistration.Infrastructure;
using UserRegistration.Infrastructure.Persistence;
using UserRegistration.Infrastructure.Security;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName);
var jwtOptions = jwtSection.Get<JwtOptions>()
    ?? throw new InvalidOperationException("La configuracion JWT es obligatoria.");

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "User Registration API",
        Version = "v1",
        Description = "API para autenticacion, recuperacion de contrasena y administracion CRUD de usuarios, clientes y proveedores.",
        Contact = new OpenApiContact
        {
            Name = "Equipo de desarrollo",
            Email = "arquitectura@local.dev"
        }
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Token JWT obtenido en /api/users/login"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DocumentTitle = "User Registration API Docs";
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "User Registration API v1");
    options.RoutePrefix = "swagger";
});
app.UseHttpsRedirection();
app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();

var users = app.MapGroup("/api/users").WithTags("Users");
var clients = app.MapGroup("/api/clients").WithTags("Clients").RequireAuthorization();
var suppliers = app.MapGroup("/api/suppliers").WithTags("Suppliers").RequireAuthorization();

users.MapPost(
        "/register",
        async (
            RegisterUserHttpRequest request,
            IUserRegistrationService registrationService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var result = await registrationService.RegisterAsync(
                    new RegisterUserRequest(
                        request.FirstName,
                        request.LastName,
                        request.Email,
                        request.Password),
                    cancellationToken);

                return Results.Created($"/api/users/{result.Id}", result);
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("RegisterUser")
    .WithSummary("Registra un usuario publico.")
    .WithDescription("Crea una cuenta de acceso usando nombre, apellido, correo y contrasena.")
    .Produces<RegisterUserResponse>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .WithOpenApi();

users.MapPost(
        "/recover-password",
        async (
            RequestPasswordRecoveryHttpRequest request,
            IPasswordRecoveryService passwordRecoveryService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var result = await passwordRecoveryService.RequestAsync(
                    new RequestPasswordRecoveryRequest(request.Email),
                    cancellationToken);

                return Results.Ok(result);
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("RequestPasswordRecovery")
    .WithSummary("Solicita recuperacion de contrasena.")
    .WithDescription("Recibe un correo electronico y responde de forma generica para no revelar existencia de cuentas.")
    .Produces<RequestPasswordRecoveryResponse>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .WithOpenApi();

users.MapPost(
        "/login",
        async (
            LoginHttpRequest request,
            IAuthenticationService authenticationService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var result = await authenticationService.LoginAsync(
                    new LoginRequest(request.Email, request.Password),
                    cancellationToken);

                return Results.Ok(result);
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("LoginUser")
    .WithSummary("Inicia sesion en la plataforma.")
    .WithDescription("Valida credenciales de un usuario registrado y devuelve datos basicos de sesion.")
    .Produces<LoginResponse>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .WithOpenApi();

users.MapGet("/", async (IUserCrudService userCrudService, CancellationToken cancellationToken) =>
        Results.Ok(await userCrudService.GetAllAsync(cancellationToken)))
    .RequireAuthorization()
    .WithName("GetUsers")
    .WithSummary("Obtiene todos los usuarios.")
    .WithDescription("Devuelve el listado completo de usuarios administrativos registrados.")
    .Produces<IReadOnlyCollection<UserCrudResponse>>(StatusCodes.Status200OK)
    .WithOpenApi();

users.MapGet(
        "/{id:guid}",
        async (Guid id, IUserCrudService userCrudService, CancellationToken cancellationToken) =>
        {
            try
            {
                return Results.Ok(await userCrudService.GetByIdAsync(id, cancellationToken));
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .RequireAuthorization()
    .WithName("GetUserById")
    .WithSummary("Obtiene un usuario por identificador.")
    .Produces<UserCrudResponse>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithOpenApi();

users.MapPost(
        "/",
        async (
            CreateUserCrudHttpRequest request,
            IUserCrudService userCrudService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var result = await userCrudService.CreateAsync(
                    new CreateUserCrudRequest(request.FirstName, request.LastName, request.Email, request.Password),
                    cancellationToken);

                return Results.Created($"/api/users/{result.Id}", result);
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .RequireAuthorization()
    .WithName("CreateUser")
    .WithSummary("Crea un usuario desde el CRUD.")
    .Produces<UserCrudResponse>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .WithOpenApi();

users.MapPut(
        "/{id:guid}",
        async (
            Guid id,
            UpdateUserCrudHttpRequest request,
            IUserCrudService userCrudService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                return Results.Ok(await userCrudService.UpdateAsync(
                    id,
                    new UpdateUserCrudRequest(request.FirstName, request.LastName, request.Email, request.Password),
                    cancellationToken));
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .RequireAuthorization()
    .WithName("UpdateUser")
    .WithSummary("Actualiza un usuario existente.")
    .Produces<UserCrudResponse>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithOpenApi();

users.MapDelete(
        "/{id:guid}",
        async (Guid id, IUserCrudService userCrudService, CancellationToken cancellationToken) =>
        {
            try
            {
                await userCrudService.DeleteAsync(id, cancellationToken);
                return Results.NoContent();
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .RequireAuthorization()
    .WithName("DeleteUser")
    .WithSummary("Elimina un usuario.")
    .Produces(StatusCodes.Status204NoContent)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithOpenApi();

clients.MapGet("/", async (IClientCrudService clientCrudService, CancellationToken cancellationToken) =>
        Results.Ok(await clientCrudService.GetAllAsync(cancellationToken)))
    .WithName("GetClients")
    .WithSummary("Obtiene todos los clientes.")
    .Produces<IReadOnlyCollection<ClientCrudResponse>>(StatusCodes.Status200OK)
    .WithOpenApi();

clients.MapGet(
        "/{id:guid}",
        async (Guid id, IClientCrudService clientCrudService, CancellationToken cancellationToken) =>
        {
            try
            {
                return Results.Ok(await clientCrudService.GetByIdAsync(id, cancellationToken));
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("GetClientById")
    .WithSummary("Obtiene un cliente por identificador.")
    .Produces<ClientCrudResponse>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithOpenApi();

clients.MapPost(
        "/",
        async (
            CreateClientCrudHttpRequest request,
            IClientCrudService clientCrudService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var result = await clientCrudService.CreateAsync(
                    new CreateClientCrudRequest(request.FirstName, request.LastName, request.Email, request.Phone),
                    cancellationToken);

                return Results.Created($"/api/clients/{result.Id}", result);
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("CreateClient")
    .WithSummary("Crea un cliente.")
    .Produces<ClientCrudResponse>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .WithOpenApi();

clients.MapPut(
        "/{id:guid}",
        async (
            Guid id,
            UpdateClientCrudHttpRequest request,
            IClientCrudService clientCrudService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                return Results.Ok(await clientCrudService.UpdateAsync(
                    id,
                    new UpdateClientCrudRequest(request.FirstName, request.LastName, request.Email, request.Phone),
                    cancellationToken));
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("UpdateClient")
    .WithSummary("Actualiza un cliente.")
    .Produces<ClientCrudResponse>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithOpenApi();

clients.MapDelete(
        "/{id:guid}",
        async (Guid id, IClientCrudService clientCrudService, CancellationToken cancellationToken) =>
        {
            try
            {
                await clientCrudService.DeleteAsync(id, cancellationToken);
                return Results.NoContent();
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("DeleteClient")
    .WithSummary("Elimina un cliente.")
    .Produces(StatusCodes.Status204NoContent)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithOpenApi();

suppliers.MapGet("/", async (ISupplierCrudService supplierCrudService, CancellationToken cancellationToken) =>
        Results.Ok(await supplierCrudService.GetAllAsync(cancellationToken)))
    .WithName("GetSuppliers")
    .WithSummary("Obtiene todos los proveedores.")
    .Produces<IReadOnlyCollection<SupplierCrudResponse>>(StatusCodes.Status200OK)
    .WithOpenApi();

suppliers.MapGet(
        "/{id:guid}",
        async (Guid id, ISupplierCrudService supplierCrudService, CancellationToken cancellationToken) =>
        {
            try
            {
                return Results.Ok(await supplierCrudService.GetByIdAsync(id, cancellationToken));
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("GetSupplierById")
    .WithSummary("Obtiene un proveedor por identificador.")
    .Produces<SupplierCrudResponse>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithOpenApi();

suppliers.MapPost(
        "/",
        async (
            CreateSupplierCrudHttpRequest request,
            ISupplierCrudService supplierCrudService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var result = await supplierCrudService.CreateAsync(
                    new CreateSupplierCrudRequest(
                        request.CompanyName,
                        request.ContactName,
                        request.Email,
                        request.Phone),
                    cancellationToken);

                return Results.Created($"/api/suppliers/{result.Id}", result);
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("CreateSupplier")
    .WithSummary("Crea un proveedor.")
    .Produces<SupplierCrudResponse>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .WithOpenApi();

suppliers.MapPut(
        "/{id:guid}",
        async (
            Guid id,
            UpdateSupplierCrudHttpRequest request,
            ISupplierCrudService supplierCrudService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                return Results.Ok(await supplierCrudService.UpdateAsync(
                    id,
                    new UpdateSupplierCrudRequest(
                        request.CompanyName,
                        request.ContactName,
                        request.Email,
                        request.Phone),
                    cancellationToken));
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("UpdateSupplier")
    .WithSummary("Actualiza un proveedor.")
    .Produces<SupplierCrudResponse>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithOpenApi();

suppliers.MapDelete(
        "/{id:guid}",
        async (Guid id, ISupplierCrudService supplierCrudService, CancellationToken cancellationToken) =>
        {
            try
            {
                await supplierCrudService.DeleteAsync(id, cancellationToken);
                return Results.NoContent();
            }
            catch (Exception exception)
            {
                return MapException(exception);
            }
        })
    .WithName("DeleteSupplier")
    .WithSummary("Elimina un proveedor.")
    .Produces(StatusCodes.Status204NoContent)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithOpenApi();

app.Run();

static IResult MapException(Exception exception) =>
    exception switch
    {
        ValidationException validationException => Results.Problem(
            detail: validationException.Message,
            statusCode: StatusCodes.Status400BadRequest,
            title: "Solicitud invalida"),
        NotFoundException notFoundException => Results.Problem(
            detail: notFoundException.Message,
            statusCode: StatusCodes.Status404NotFound,
            title: "Recurso no encontrado"),
        _ => Results.Problem(
            detail: "Se produjo un error no controlado.",
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Error interno")
    };
