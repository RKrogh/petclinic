using Microsoft.EntityFrameworkCore;
using PetClinic.Domain;

namespace PetClinic.Data;

public sealed class PetClinicDbContext(DbContextOptions<PetClinicDbContext> options) : DbContext(options)
{
    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<PetType> PetTypes => Set<PetType>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<Vet> Vets => Set<Vet>();
    public DbSet<Specialty> Specialties => Set<Specialty>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Owner>(e =>
        {
            e.ToTable("owners");
            e.Property(o => o.FirstName).HasMaxLength(30).IsRequired();
            e.Property(o => o.LastName).HasMaxLength(30).IsRequired();
            e.Property(o => o.Address).HasMaxLength(255).IsRequired();
            e.Property(o => o.City).HasMaxLength(80).IsRequired();
            e.Property(o => o.Telephone).HasMaxLength(20).IsRequired();
            e.HasIndex(o => o.LastName);
            e.HasMany(o => o.Pets).WithOne(p => p.Owner).HasForeignKey(p => p.OwnerId);
        });

        modelBuilder.Entity<Pet>(e =>
        {
            e.ToTable("pets");
            e.Property(p => p.Name).HasMaxLength(30).IsRequired();
            e.HasOne(p => p.Type).WithMany().HasForeignKey(p => p.TypeId);
            e.HasMany(p => p.Visits).WithOne(v => v.Pet).HasForeignKey(v => v.PetId);
            e.HasIndex(p => p.Name);
        });

        modelBuilder.Entity<PetType>(e =>
        {
            e.ToTable("types");
            e.Property(t => t.Name).HasMaxLength(80).IsRequired();
            e.HasIndex(t => t.Name);
        });

        modelBuilder.Entity<Visit>(e =>
        {
            e.ToTable("visits");
            e.Property(v => v.Description).HasMaxLength(255).IsRequired();
            e.HasIndex(v => v.PetId);
        });

        modelBuilder.Entity<Vet>(e =>
        {
            e.ToTable("vets");
            e.Property(v => v.FirstName).HasMaxLength(30).IsRequired();
            e.Property(v => v.LastName).HasMaxLength(30).IsRequired();
            e.HasIndex(v => v.LastName);
            e.HasMany(v => v.Specialties).WithMany(s => s.Vets)
                .UsingEntity("vet_specialties",
                    l => l.HasOne(typeof(Specialty)).WithMany().HasForeignKey("SpecialtyId"),
                    r => r.HasOne(typeof(Vet)).WithMany().HasForeignKey("VetId"));
        });

        modelBuilder.Entity<Specialty>(e =>
        {
            e.ToTable("specialties");
            e.Property(s => s.Name).HasMaxLength(80).IsRequired();
            e.HasIndex(s => s.Name);
        });
    }
}
