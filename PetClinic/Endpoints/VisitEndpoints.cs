using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PetClinic.Data;
using PetClinic.Domain;

namespace PetClinic.Endpoints;

public sealed record CreateVisitRequest(DateOnly Date, string Description);

public static class VisitEndpoints
{
    public static RouteGroupBuilder MapVisitEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/owners/{ownerId:int}/pets/{petId:int}/visits", CreateVisit)
            .WithName("CreateVisit");

        return group;
    }

    private static async Task<Results<Created, NotFound, ValidationProblem>> CreateVisit(
        int ownerId,
        int petId,
        CreateVisitRequest request,
        PetClinicDbContext db,
        IValidator<CreateVisitRequest> validator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return TypedResults.ValidationProblem(validation.ToDictionary());

        var pet = await db.Pets.FirstOrDefaultAsync(p => p.Id == petId && p.OwnerId == ownerId);
        if (pet is null)
            return TypedResults.NotFound();

        var visit = new Visit
        {
            PetId = petId,
            Date = request.Date,
            Description = request.Description
        };

        db.Visits.Add(visit);
        await db.SaveChangesAsync();

        return TypedResults.Created($"/api/owners/{ownerId}/pets/{petId}/visits/{visit.Id}");
    }
}
