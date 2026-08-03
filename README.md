# clean-architecture-cqrs-template

.NET 9 API using Clean Architecture, CQRS, and MediatR.

## Run

Requires .NET 9 SDK and SQL Server.

```bash
dotnet run --project src/Api
```

Optional SQL via Docker (adjust the connection string if you use this — default appsettings use Windows Trusted Connection):

```bash
docker compose up -d
```

Dev bootstrap applies EF migrations and seeds `dev@local` / `Password1!` (development only).

- API: https://localhost:7085
- Scalar: https://localhost:7085/scalar/v1
- Samples: `src/Api/CleanArchitecture.Api.http`

Override JWT and connection strings with user secrets or environment variables in real environments. Do not ship the sample signing key.

## Auth

`POST /api/auth/register` then `POST /api/auth/login` for a bearer token. Todo endpoints require authorization.

## Tests

```bash
dotnet test
```

## Migrations

```bash
dotnet ef migrations add <Name> --project src/Infrastructure --startup-project src/Api
```
