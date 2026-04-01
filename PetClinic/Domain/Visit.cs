namespace PetClinic.Domain;

public sealed class Visit
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;
    public required DateOnly Date { get; set; }
    public required string Description { get; set; }
}
