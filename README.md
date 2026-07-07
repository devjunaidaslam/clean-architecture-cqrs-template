# clean-architecture-cqrs-template

Starter solution for .NET 9 APIs — Clean Architecture, CQRS, MediatR.

## Layout

- `src/Domain` — entities, domain events, write repository contracts
- `src/Application` — commands, queries, validation, read repository contracts
- `src/Infrastructure` — EF Core, Identity, repository implementations
- `src/Api` — HTTP endpoints, auth, exception handling
- `tests` — domain and application unit tests

## Prerequisites

- .NET 9 SDK
- SQL Server (local instance)
- Connection string in `src/Api/appsettings.json` points to `CleanArchitectureDb`

## Run locally

```bash
dotnet run --project src/Api
```

Development startup applies EF migrations and seeds `dev@local` / `Password1!`.

- API: https://localhost:7085
- Scalar: https://localhost:7085/scalar/v1
- Sample requests: `src/Api/CleanArchitecture.Api.http`

## Auth

Register via `POST /api/auth/register`, then `POST /api/auth/login` for a bearer token. Todo endpoints require authorization.

## Adding a feature

1. Model the aggregate and events in Domain.
2. Add command/query handlers under `Application/Features`.
3. Add EF configuration and repositories in Infrastructure.
4. Map minimal endpoints in `Api/Endpoints`.

## CI

GitHub Actions runs `dotnet build` and `dotnet test` on Ubuntu for every push and pull request.
