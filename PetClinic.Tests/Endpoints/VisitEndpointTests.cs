using System.Net;
using System.Net.Http.Json;
using PetClinic.Endpoints;

namespace PetClinic.Tests.Endpoints;

public sealed class VisitEndpointTests(PetClinicWebFactory factory) : IClassFixture<PetClinicWebFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CreateVisit_ValidRequest_Returns201()
    {
        // Owner 1 (George Franklin) has pet Leo (pet id 1)
        var request = new CreateVisitRequest(new DateOnly(2024, 6, 15), "annual checkup");

        var response = await _client.PostAsJsonAsync("/api/owners/1/pets/1/visits", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateVisit_InvalidPet_Returns404()
    {
        var request = new CreateVisitRequest(new DateOnly(2024, 6, 15), "checkup");

        var response = await _client.PostAsJsonAsync("/api/owners/1/pets/9999/visits", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
