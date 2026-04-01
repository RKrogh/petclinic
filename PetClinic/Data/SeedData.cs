using PetClinic.Domain;

namespace PetClinic.Data;

public static class SeedData
{
    public static void Initialize(PetClinicDbContext db)
    {
        if (db.Owners.Any())
            return;

        // Pet types
        var cat = new PetType { Name = "cat" };
        var dog = new PetType { Name = "dog" };
        var lizard = new PetType { Name = "lizard" };
        var snake = new PetType { Name = "snake" };
        var bird = new PetType { Name = "bird" };
        var hamster = new PetType { Name = "hamster" };
        db.PetTypes.AddRange(cat, dog, lizard, snake, bird, hamster);

        // Specialties
        var radiology = new Specialty { Name = "radiology" };
        var surgery = new Specialty { Name = "surgery" };
        var dentistry = new Specialty { Name = "dentistry" };
        db.Specialties.AddRange(radiology, surgery, dentistry);

        // Vets
        db.Vets.AddRange(
            new Vet { FirstName = "James", LastName = "Carter" },
            new Vet { FirstName = "Helen", LastName = "Leary", Specialties = [radiology] },
            new Vet { FirstName = "Linda", LastName = "Douglas", Specialties = [surgery, dentistry] },
            new Vet { FirstName = "Rafael", LastName = "Ortega", Specialties = [surgery] },
            new Vet { FirstName = "Henry", LastName = "Stevens", Specialties = [radiology] },
            new Vet { FirstName = "Sharon", LastName = "Jenkins" }
        );

        // Owners with pets and visits
        var owner1 = new Owner
        {
            FirstName = "George", LastName = "Franklin",
            Address = "110 W. Liberty St.", City = "Madison", Telephone = "6085551023",
            Pets =
            [
                new Pet { Name = "Leo", BirthDate = new DateOnly(2010, 9, 7), Type = cat }
            ]
        };

        var owner2 = new Owner
        {
            FirstName = "Betty", LastName = "Davis",
            Address = "638 Cardinal Ave.", City = "Sun Prairie", Telephone = "6085551749",
            Pets =
            [
                new Pet { Name = "Basil", BirthDate = new DateOnly(2012, 8, 6), Type = hamster }
            ]
        };

        var owner3 = new Owner
        {
            FirstName = "Eduardo", LastName = "Rodriquez",
            Address = "2693 Commerce St.", City = "McFarland", Telephone = "6085558763",
            Pets =
            [
                new Pet { Name = "Rosy", BirthDate = new DateOnly(2011, 4, 17), Type = dog },
                new Pet { Name = "Jewel", BirthDate = new DateOnly(2010, 3, 7), Type = dog }
            ]
        };

        var owner4 = new Owner
        {
            FirstName = "Harold", LastName = "Davis",
            Address = "563 Friendly St.", City = "Windsor", Telephone = "6085553198",
            Pets =
            [
                new Pet { Name = "Iggy", BirthDate = new DateOnly(2010, 11, 30), Type = lizard }
            ]
        };

        var owner5 = new Owner
        {
            FirstName = "Peter", LastName = "McTavish",
            Address = "2387 S. Fair Way", City = "Madison", Telephone = "6085552765",
            Pets =
            [
                new Pet { Name = "George", BirthDate = new DateOnly(2010, 1, 20), Type = snake }
            ]
        };

        var owner6 = new Owner
        {
            FirstName = "Jean", LastName = "Coleman",
            Address = "105 N. Lake St.", City = "Monona", Telephone = "6085552654",
            Pets =
            [
                new Pet
                {
                    Name = "Samantha", BirthDate = new DateOnly(2012, 9, 4), Type = cat,
                    Visits =
                    [
                        new Visit { Date = new DateOnly(2013, 1, 1), Description = "rabies shot" },
                        new Visit { Date = new DateOnly(2013, 1, 4), Description = "neutered" }
                    ]
                },
                new Pet { Name = "Max", BirthDate = new DateOnly(2012, 9, 4), Type = cat }
            ]
        };

        var owner7 = new Owner
        {
            FirstName = "Jeff", LastName = "Black",
            Address = "1450 Oak Blvd.", City = "Monona", Telephone = "6085555387",
            Pets =
            [
                new Pet
                {
                    Name = "Lucky", BirthDate = new DateOnly(2011, 8, 6), Type = bird,
                    Visits =
                    [
                        new Visit { Date = new DateOnly(2013, 1, 2), Description = "rabies shot" }
                    ]
                }
            ]
        };

        var owner8 = new Owner
        {
            FirstName = "Maria", LastName = "Escobito",
            Address = "345 Maple St.", City = "Madison", Telephone = "6085557683",
            Pets =
            [
                new Pet { Name = "Mulligan", BirthDate = new DateOnly(2007, 2, 24), Type = dog }
            ]
        };

        var owner9 = new Owner
        {
            FirstName = "David", LastName = "Schroeder",
            Address = "2749 Blackhawk Trail", City = "Madison", Telephone = "6085559435",
            Pets =
            [
                new Pet
                {
                    Name = "Freddy", BirthDate = new DateOnly(2010, 3, 9), Type = bird,
                    Visits =
                    [
                        new Visit { Date = new DateOnly(2013, 1, 3), Description = "neutered" }
                    ]
                }
            ]
        };

        var owner10 = new Owner
        {
            FirstName = "Carlos", LastName = "Estaban",
            Address = "2335 Independence La.", City = "Waunakee", Telephone = "6085555487",
            Pets =
            [
                new Pet { Name = "Sly", BirthDate = new DateOnly(2012, 6, 8), Type = cat }
            ]
        };

        db.Owners.AddRange(owner1, owner2, owner3, owner4, owner5, owner6, owner7, owner8, owner9, owner10);
        db.SaveChanges();
    }
}
