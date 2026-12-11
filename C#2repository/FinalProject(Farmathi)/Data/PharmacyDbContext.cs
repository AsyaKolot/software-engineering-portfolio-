using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext() { }

    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options) { }

    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<Discount> Discounts => Set<Discount>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<ActiveSubstance> ActiveSubstances => Set<ActiveSubstance>();
    public DbSet<Pharmacy> Pharmacies => Set<Pharmacy>();
    public DbSet<Pharmacist> Pharmacists => Set<Pharmacist>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<DrugComposition> DrugCompositions => Set<DrugComposition>();
    public DbSet<MedicalProduct> MedicalProducts => Set<MedicalProduct>();
    public DbSet<MedicalDevice> MedicalDevices => Set<MedicalDevice>();
    public DbSet<MedicalEquipment> MedicalEquipments => Set<MedicalEquipment>();
    public DbSet<Parapharmaceutical> Parapharmaceuticals => Set<Parapharmaceutical>();
    public DbSet<PharmacyStock> PharmacyStocks => Set<PharmacyStock>();
    public DbSet<Supply> Supplies => Set<Supply>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=pharmacy_network.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DrugComposition>()
            .HasKey(dc => new { dc.SubstanceId, dc.DrugId });

        foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}