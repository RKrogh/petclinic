# PetClinic .NET 10

## What This Is
A .NET 10 minimal API adaptation of the classic Spring PetClinic, built as a workshop reference codebase.

## Architecture
- **Minimal APIs** — no MVC controllers, endpoint classes with static extension methods
- **EF Core 10 + PostgreSQL** — docker-compose for DB, EnsureCreated + seed data on startup
- **Flat sealed POCOs** — no base entity classes, uses `required`, `DateOnly`, collection expressions
- **FluentValidation** — validators in `Validation/Validators.cs`
- **Problem Details (RFC 9457)** for error responses
- **IMemoryCache** on vet queries only
- **xUnit + WebApplicationFactory** for integration tests
- **Vanilla JS + Pico CSS** frontend (static files in wwwroot/)

## Project Layout
```
PetClinic/          — main web project
PetClinic.Tests/    — integration tests
docker-compose.yml  — PostgreSQL
```

## Running
```bash
docker compose up -d        # start postgres
dotnet run --project PetClinic
```

## Conventions
- File-scoped namespaces
- Primary constructors where applicable
- Nullable enabled
- DTOs as records, co-located in endpoint files
- Manual DTO mapping (no AutoMapper)
- No repository wrapper — DbContext used directly in endpoints
