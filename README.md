# PetClinic .NET 10

A .NET 10 adaptation of the classic [Spring PetClinic](https://github.com/spring-projects/spring-petclinic), built as a workshop reference codebase. It demonstrates minimal APIs, EF Core with PostgreSQL, validation, caching, and a vanilla JS frontend -- all in a single project that's easy to explore and extend.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (10.0.201 or later)
- [Docker](https://www.docker.com/) (for PostgreSQL)

## Getting Started

1. **Start PostgreSQL**

   ```bash
   docker compose up -d
   ```

   This launches a PostgreSQL 17 container on port 5432 with database `petclinic`.

2. **Run the application**

   ```bash
   dotnet run --project PetClinic
   ```

   On first startup the app creates the database schema and seeds sample data (owners, pets, vets, visits).

3. **Open in browser**

   | URL | Description |
   |-----|-------------|
   | http://localhost:5291 | Web UI |
   | http://localhost:5291/scalar/v1 | Interactive API docs (Scalar) |
   | http://localhost:5291/health | Health check endpoint |

## Project Structure

```
PetClinic/
  Domain/         Entities (Owner, Pet, PetType, Vet, Specialty, Visit)
  Data/           DbContext and seed data
  Endpoints/      Minimal API endpoint classes with co-located DTOs
  Validation/     FluentValidation validators
  wwwroot/        Static frontend (vanilla JS + Pico CSS)
  Program.cs      Application bootstrap and middleware pipeline
docker-compose.yml   PostgreSQL service
global.json          SDK version pinning
PetClinic.slnx       Solution file
```

## Tech Stack

- .NET 10 Minimal APIs
- EF Core 10 + PostgreSQL (Npgsql)
- FluentValidation
- Scalar (OpenAPI documentation UI)
- IMemoryCache (vet query caching)
- Problem Details (RFC 9457) for error responses
- Health checks with EF Core DbContext probe
- Vanilla JS + Pico CSS frontend

## API Endpoints

All API routes are prefixed with `/api`.

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/owners?lastName=&page=1` | Search owners (paginated, or single detail if exactly one match) |
| GET | `/api/owners/{id}` | Get owner by ID with pets and visits |
| POST | `/api/owners` | Create a new owner |
| PUT | `/api/owners/{id}` | Update an existing owner |
| GET | `/api/pettypes` | List all pet types |
| POST | `/api/owners/{ownerId}/pets` | Add a pet to an owner |
| PUT | `/api/owners/{ownerId}/pets/{petId}` | Update a pet |
| POST | `/api/owners/{ownerId}/pets/{petId}/visits` | Record a visit for a pet |
| GET | `/api/vets?page=1` | List veterinarians (paginated, cached) |
| GET | `/oups` | Error demo endpoint (throws on purpose) |
| GET | `/health` | Health check |

## Running Tests

```bash
dotnet test
```

Tests use an in-memory SQLite database via `WebApplicationFactory` -- no Docker required. 15 integration tests cover all endpoint groups.

## Based On

This project is adapted from the [Spring PetClinic](https://github.com/spring-projects/spring-petclinic), a well-known sample application in the Java/Spring ecosystem. The domain model, seed data, and UI flow are faithful to the original. The implementation has been rebuilt from scratch using .NET 10 minimal APIs, EF Core, and a static JS frontend instead of Spring MVC and Thymeleaf.
