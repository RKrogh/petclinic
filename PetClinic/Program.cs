using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PetClinic.Data;
using PetClinic.Endpoints;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Data
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<PetClinicDbContext>(options =>
    options.UseNpgsql(connectionString, o => o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));

// Caching
builder.Services.AddMemoryCache();

// Validation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// OpenAPI
builder.Services.AddOpenApi();

// Health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<PetClinicDbContext>();

// Problem Details
builder.Services.AddProblemDetails();

var app = builder.Build();

// Initialize DB
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PetClinicDbContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

// Middleware
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseStaticFiles();

// OpenAPI + Scalar
app.MapOpenApi();
app.MapScalarApiReference();

// Health
app.MapHealthChecks("/health");

// Error demo
app.MapGet("/oups", () =>
{
    throw new InvalidOperationException("Expected error for demo purposes.");
});

// API routes
var api = app.MapGroup("/api");
api.MapOwnerEndpoints();
api.MapPetEndpoints();
api.MapVisitEndpoints();
api.MapVetEndpoints();

// SPA fallback
app.MapFallbackToFile("index.html");

app.Run();

// Make Program accessible for WebApplicationFactory in tests
public partial class Program;
