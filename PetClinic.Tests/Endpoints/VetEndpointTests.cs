using System.Net.Http.Json;
using PetClinic.Endpoints;

namespace PetClinic.Tests.Endpoints;

public sealed class VetEndpointTests(PetClinicWebFactory factory) : IClassFixture<PetClinicWebFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetVets_ReturnsPaginatedVets()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<VetResponse>>("/api/vets");

        Assert.NotNull(result);
        Assert.Equal(6, result.TotalCount);
        Assert.Equal(5, result.Items.Count);
        Assert.Equal(1, result.Page);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public async Task GetVets_IncludesSpecialties()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<VetResponse>>("/api/vets");

        Assert.NotNull(result);

        // James Carter has no specialties
        var carter = result.Items.Single(v => v.LastName == "Carter");
        Assert.Empty(carter.Specialties);

        // Linda Douglas has surgery + dentistry
        var douglas = result.Items.Single(v => v.LastName == "Douglas");
        Assert.Equal(2, douglas.Specialties.Count);
        Assert.Contains("surgery", douglas.Specialties);
        Assert.Contains("dentistry", douglas.Specialties);
    }
}
