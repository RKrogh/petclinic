using System.Net;
using System.Net.Http.Json;
using PetClinic.Endpoints;

namespace PetClinic.Tests.Endpoints;

public sealed class OwnerEndpointTests(PetClinicWebFactory factory) : IClassFixture<PetClinicWebFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task SearchOwners_ReturnsPagedResults()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<OwnerSummary>>("/api/owners");

        Assert.NotNull(result);
        Assert.Equal(1, result.Page);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(10, result.TotalCount);
        Assert.Equal(5, result.Items.Count);
    }

    [Fact]
    public async Task SearchOwners_WithLastName_FiltersResults()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<OwnerSummary>>("/api/owners?lastName=Davis");

        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, o => Assert.Contains("Davis", o.LastName));
    }

    [Fact]
    public async Task SearchOwners_SingleResult_ReturnsDetail()
    {
        // "Franklin" matches exactly one owner, so the API returns OwnerDetail directly
        var result = await _client.GetFromJsonAsync<OwnerDetail>("/api/owners?lastName=Franklin");

        Assert.NotNull(result);
        Assert.Equal("George", result.FirstName);
        Assert.Equal("Franklin", result.LastName);
        Assert.Single(result.Pets);
        Assert.Equal("Leo", result.Pets[0].Name);
    }

    [Fact]
    public async Task GetOwnerById_ReturnsOwnerWithPets()
    {
        // Owner 1 = George Franklin with pet Leo
        var result = await _client.GetFromJsonAsync<OwnerDetail>("/api/owners/1");

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("George", result.FirstName);
        Assert.Equal("Franklin", result.LastName);
        Assert.Single(result.Pets);
        Assert.Equal("Leo", result.Pets[0].Name);
        Assert.Equal("cat", result.Pets[0].Type);
    }

    [Fact]
    public async Task GetOwnerById_NotFound_Returns404()
    {
        var response = await _client.GetAsync("/api/owners/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateOwner_ValidRequest_Returns201()
    {
        var request = new CreateOwnerRequest("Test", "Testsson", "123 Test St.", "Testville", "1234567890");

        var response = await _client.PostAsJsonAsync("/api/owners", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<OwnerDetail>();
        Assert.NotNull(created);
        Assert.Equal("Test", created.FirstName);
        Assert.Equal("Testsson", created.LastName);
        Assert.True(created.Id > 0);
    }

    [Fact]
    public async Task CreateOwner_InvalidTelephone_ReturnsValidationError()
    {
        var request = new CreateOwnerRequest("Bad", "Phone", "123 St.", "City", "not-a-phone");

        var response = await _client.PostAsJsonAsync("/api/owners", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateOwner_ValidRequest_Returns204()
    {
        var request = new UpdateOwnerRequest("George", "Franklin", "999 New St.", "NewCity", "6085551023");

        var response = await _client.PutAsJsonAsync("/api/owners/1", request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify the update persisted
        var updated = await _client.GetFromJsonAsync<OwnerDetail>("/api/owners/1");
        Assert.NotNull(updated);
        Assert.Equal("999 New St.", updated.Address);
        Assert.Equal("NewCity", updated.City);
    }
}
