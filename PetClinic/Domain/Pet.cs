namespace PetClinic.Domain;

public sealed class Pet
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required DateOnly BirthDate { get; set; }
    public int TypeId { get; set; }
    public PetType Type { get; set; } = null!;
    public int OwnerId { get; set; }
    public Owner Owner { get; set; } = null!;
    public List<Visit> Visits { get; set; } = [];
}
