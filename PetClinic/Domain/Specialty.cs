namespace PetClinic.Domain;

public sealed class Specialty
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Vet> Vets { get; set; } = [];
}
