using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PetClinic.Data;

namespace PetClinic.Endpoints;

public sealed record VetResponse(int Id, string FirstName, string LastName, IReadOnlyList<string> Specialties);

public static class VetEndpoints
{
    private const string VetsCacheKey = "vets";
    private const int PageSize = 5;

    public static RouteGroupBuilder MapVetEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/vets", GetVets)
            .WithName("GetVets");

        return group;
    }

    private static async Task<Ok<PagedResult<VetResponse>>> GetVets(
        PetClinicDbContext db,
        IMemoryCache cache,
        int page = 1)
    {
        if (page < 1) page = 1;

        var vets = await cache.GetOrCreateAsync(VetsCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);

            return await db.Vets
                .Include(v => v.Specialties)
                .OrderBy(v => v.LastName)
                .ThenBy(v => v.FirstName)
                .Select(v => new VetResponse(
                    v.Id,
                    v.FirstName,
                    v.LastName,
                    v.Specialties.Select(s => s.Name).ToList()))
                .ToListAsync();
        });

        var allVets = vets!;
        var totalCount = allVets.Count;
        var items = allVets
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToList();

        var result = new PagedResult<VetResponse>(items, page, PageSize, totalCount);

        return TypedResults.Ok(result);
    }
}
