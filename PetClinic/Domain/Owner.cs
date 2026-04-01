namespace PetClinic.Domain;

public sealed class Owner
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Address { get; set; }
    public required string City { get; set; }
    public required string Telephone { get; set; }
    public List<Pet> Pets { get; set; } = [];
}
