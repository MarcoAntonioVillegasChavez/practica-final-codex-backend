# User Registration Backend

API en `.NET 9` con Clean Architecture, EF Core, PostgreSQL y autenticacion JWT para login y acceso a modulos administrativos.

## Estructura

- `src/UserRegistration.Api`: API minimal con Swagger, JWT y CORS.
- `src/UserRegistration.Application`: casos de uso, contratos y abstracciones.
- `src/UserRegistration.Domain`: entidades de dominio.
- `src/UserRegistration.Infrastructure`: persistencia EF Core, seguridad y servicios externos.
- `tests/UserRegistration.Application.Tests`: pruebas unitarias de la capa de aplicacion.

## Requisitos

- `.NET SDK 9`
- Docker Desktop o una instancia local de PostgreSQL

## Base de datos local

```bash
docker compose up -d
```

Conexion por defecto:

- Host: `localhost`
- Port: `5432`
- Database: `user_registration_db_dev`
- User: `postgres`
- Password: `postgres`

## Ejecutar la API

```bash
dotnet restore
dotnet run --project .\src\UserRegistration.Api
```

La API aplica migraciones pendientes al iniciar.

## Configuracion

Archivo principal: [appsettings.Development.json](/C:/Users/marco.villegas.ADAUTOCOM/Documents/nuevo-proyecto-web-login/backend/src/UserRegistration.Api/appsettings.Development.json)

Secciones relevantes:

- `ConnectionStrings:PostgreSql`
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:SigningKey`
- `Jwt:ExpirationMinutes`

## Endpoints

- `POST /api/users/register`
- `POST /api/users/login`
- `POST /api/users/recover-password`
- `GET|POST|PUT|DELETE /api/users`
- `GET|POST|PUT|DELETE /api/clients`
- `GET|POST|PUT|DELETE /api/suppliers`

Los endpoints CRUD requieren un bearer token emitido por `POST /api/users/login`.

## Pruebas

```bash
dotnet test .\UserRegistrationSystem.sln
```
