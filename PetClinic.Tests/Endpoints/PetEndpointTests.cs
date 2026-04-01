using System.Net;
using System.Net.Http.Json;
using PetClinic.Endpoints;

namespace PetClinic.Tests.Endpoints;

public sealed class PetEndpointTests(PetClinicWebFactory factory) : IClassFixture<PetClinicWebFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetPetTypes_ReturnsAllTypes()
    {
        var types = await _client.GetFromJsonAsync<List<PetTypeResponse>>("/api/pettypes");

        Assert.NotNull(types);
        Assert.Equal(6, types.Count);
        Assert.Contains(types, t => t.Name == "cat");
        Assert.Contains(types, t => t.Name == "dog");
    }

    [Fact]
    public async Task CreatePet_ValidRequest_Returns201()
    {
        // Get cat type id
        var types = await _client.GetFromJsonAsync<List<PetTypeResponse>>("/api/pettypes");
        var catTypeId = types!.Single(t => t.Name == "cat").Id;

        var request = new CreatePetRequest("Whiskers", new DateOnly(2020, 5, 1), catTypeId);

        var response = await _client.PostAsJsonAsync("/api/owners/1/pets", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreatePet_FutureBirthDate_ReturnsValidationError()
    {
        var request = new CreatePetRequest("TimeTraveler", DateOnly.FromDateTime(DateTime.Today.AddDays(30)), 1);

        var response = await _client.PostAsJsonAsync("/api/owners/1/pets", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
