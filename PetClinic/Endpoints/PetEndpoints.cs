using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PetClinic.Data;
using PetClinic.Domain;

namespace PetClinic.Endpoints;

public sealed record PetTypeResponse(int Id, string Name);
public sealed record CreatePetRequest(string Name, DateOnly BirthDate, int TypeId);
public sealed record UpdatePetRequest(string Name, DateOnly BirthDate, int TypeId);

public static class PetEndpoints
{
    public static RouteGroupBuilder MapPetEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/pettypes", GetPetTypes)
            .WithName("GetPetTypes");

        group.MapPost("/owners/{ownerId:int}/pets", CreatePet)
            .WithName("CreatePet");

        group.MapPut("/owners/{ownerId:int}/pets/{petId:int}", UpdatePet)
            .WithName("UpdatePet");

        return group;
    }

    private static async Task<Ok<List<PetTypeResponse>>> GetPetTypes(PetClinicDbContext db)
    {
        var types = await db.PetTypes
            .OrderBy(t => t.Name)
            .Select(t => new PetTypeResponse(t.Id, t.Name))
            .ToListAsync();

        return TypedResults.Ok(types);
    }

    private static async Task<Results<Created, NotFound, ValidationProblem, Conflict>> CreatePet(
        int ownerId,
        CreatePetRequest request,
        PetClinicDbContext db,
        IValidator<CreatePetRequest> validator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return TypedResults.ValidationProblem(validation.ToDictionary());

        var owner = await db.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.Id == ownerId);
        if (owner is null)
            return TypedResults.NotFound();

        var typeExists = await db.PetTypes.AnyAsync(t => t.Id == request.TypeId);
        if (!typeExists)
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["TypeId"] = ["Invalid pet type."]
            });

        if (owner.Pets.Any(p => p.Name.Equals(request.Name, StringComparison.OrdinalIgnoreCase)))
            return TypedResults.Conflict();

        var pet = new Pet
        {
            Name = request.Name,
            BirthDate = request.BirthDate,
            TypeId = request.TypeId,
            OwnerId = ownerId
        };

        db.Pets.Add(pet);
        await db.SaveChangesAsync();

        return TypedResults.Created($"/api/owners/{ownerId}/pets/{pet.Id}");
    }

    private static async Task<Results<NoContent, NotFound, ValidationProblem>> UpdatePet(
        int ownerId,
        int petId,
        UpdatePetRequest request,
        PetClinicDbContext db,
        IValidator<UpdatePetRequest> validator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return TypedResults.ValidationProblem(validation.ToDictionary());

        var pet = await db.Pets.FirstOrDefaultAsync(p => p.Id == petId && p.OwnerId == ownerId);
        if (pet is null)
            return TypedResults.NotFound();

        var typeExists = await db.PetTypes.AnyAsync(t => t.Id == request.TypeId);
        if (!typeExists)
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["TypeId"] = ["Invalid pet type."]
            });

        pet.Name = request.Name;
        pet.BirthDate = request.BirthDate;
        pet.TypeId = request.TypeId;

        await db.SaveChangesAsync();

        return TypedResults.NoContent();
    }
}
