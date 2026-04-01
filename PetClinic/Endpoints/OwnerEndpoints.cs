using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PetClinic.Data;
using PetClinic.Domain;

namespace PetClinic.Endpoints;

public static class OwnerEndpoints
{
    public static RouteGroupBuilder MapOwnerEndpoints(this RouteGroupBuilder group)
    {
        var owners = group.MapGroup("/owners");

        owners.MapGet("/", SearchOwners)
            .WithName("SearchOwners");

        owners.MapGet("/{id:int}", GetOwnerById)
            .WithName("GetOwnerById");

        owners.MapPost("/", CreateOwner)
            .WithName("CreateOwner");

        owners.MapPut("/{id:int}", UpdateOwner)
            .WithName("UpdateOwner");

        return group;
    }

    private static async Task<Results<Ok<OwnerDetail>, Ok<PagedResult<OwnerSummary>>>> SearchOwners(
        PetClinicDbContext db,
        string? lastName = null,
        int page = 1)
    {
        const int pageSize = 5;
        if (page < 1) page = 1;

        var query = db.Owners.AsQueryable();

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            var search = lastName.ToLower();
            query = query.Where(o => o.LastName.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync();

        // If exactly one result and we're on page 1, return the full detail
        if (totalCount == 1 && page == 1)
        {
            var owner = await query
                .Include(o => o.Pets)
                    .ThenInclude(p => p.Type)
                .Include(o => o.Pets)
                    .ThenInclude(p => p.Visits)
                .SingleAsync();

            return TypedResults.Ok(MapToDetail(owner));
        }

        var items = await query
            .OrderBy(o => o.LastName)
            .ThenBy(o => o.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OwnerSummary(o.Id, o.FirstName, o.LastName, o.Address, o.City, o.Telephone))
            .ToListAsync();

        return TypedResults.Ok(new PagedResult<OwnerSummary>(items, page, pageSize, totalCount));
    }

    private static async Task<Results<Ok<OwnerDetail>, NotFound>> GetOwnerById(
        PetClinicDbContext db,
        int id)
    {
        var owner = await db.Owners
            .Include(o => o.Pets)
                .ThenInclude(p => p.Type)
            .Include(o => o.Pets)
                .ThenInclude(p => p.Visits)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (owner is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(MapToDetail(owner));
    }

    private static async Task<Results<Created<OwnerDetail>, ValidationProblem>> CreateOwner(
        PetClinicDbContext db,
        IValidator<CreateOwnerRequest> validator,
        CreateOwnerRequest request)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return TypedResults.ValidationProblem(validationResult.ToDictionary());
        }

        var owner = new Owner
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Address = request.Address,
            City = request.City,
            Telephone = request.Telephone
        };

        db.Owners.Add(owner);
        await db.SaveChangesAsync();

        var detail = MapToDetail(owner);
        return TypedResults.Created($"/api/owners/{owner.Id}", detail);
    }

    private static async Task<Results<NoContent, NotFound, ValidationProblem>> UpdateOwner(
        PetClinicDbContext db,
        IValidator<UpdateOwnerRequest> validator,
        int id,
        UpdateOwnerRequest request)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return TypedResults.ValidationProblem(validationResult.ToDictionary());
        }

        var owner = await db.Owners.FindAsync(id);
        if (owner is null)
        {
            return TypedResults.NotFound();
        }

        owner.FirstName = request.FirstName;
        owner.LastName = request.LastName;
        owner.Address = request.Address;
        owner.City = request.City;
        owner.Telephone = request.Telephone;

        await db.SaveChangesAsync();

        return TypedResults.NoContent();
    }

    private static OwnerDetail MapToDetail(Owner owner) =>
        new(
            owner.Id,
            owner.FirstName,
            owner.LastName,
            owner.Address,
            owner.City,
            owner.Telephone,
            owner.Pets
                .OrderBy(p => p.Name)
                .Select(p => new PetDetail(
                    p.Id,
                    p.Name,
                    p.BirthDate,
                    p.Type?.Name ?? "Unknown",
                    p.Visits
                        .OrderByDescending(v => v.Date)
                        .Select(v => new VisitDetail(v.Id, v.Date, v.Description))
                        .ToList()))
                .ToList());
}

// DTOs

public sealed record CreateOwnerRequest(
    string FirstName,
    string LastName,
    string Address,
    string City,
    string Telephone);

public sealed record UpdateOwnerRequest(
    string FirstName,
    string LastName,
    string Address,
    string City,
    string Telephone);

public sealed record OwnerSummary(
    int Id,
    string FirstName,
    string LastName,
    string Address,
    string City,
    string Telephone);

public sealed record OwnerDetail(
    int Id,
    string FirstName,
    string LastName,
    string Address,
    string City,
    string Telephone,
    IReadOnlyList<PetDetail> Pets);

public sealed record PetDetail(
    int Id,
    string Name,
    DateOnly BirthDate,
    string Type,
    IReadOnlyList<VisitDetail> Visits);

public sealed record VisitDetail(
    int Id,
    DateOnly Date,
    string Description);

