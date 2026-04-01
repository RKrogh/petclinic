namespace PetClinic.Domain;

public sealed class Vet
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public List<Specialty> Specialties { get; set; } = [];
}
