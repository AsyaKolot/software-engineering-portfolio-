using GtdAnalytics.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GtdAnalytics.Data.Migration
{
    public class GtdDbContext : DbContext
    {
        public DbSet<Region> Regions { get; set; } = null!;
        public DbSet<Country> Countries { get; set; } = null!;
        public DbSet<AttackType> AttackTypes { get; set; } = null!;
        public DbSet<TargetType> TargetTypes { get; set; } = null!;
        public DbSet<PerpetratorGroup> PerpetratorGroups { get; set; } = null!;
        public DbSet<Incident> Incidents { get; set; } = null!;

        public GtdDbContext()
        {
        }

        public GtdDbContext(DbContextOptions<GtdDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=gtd_analytics.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Region>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Id).ValueGeneratedNever();
                entity.Property(r => r.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(r => r.Name).IsUnique();
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).ValueGeneratedNever();
                entity.Property(c => c.Name).IsRequired().HasMaxLength(120);
                entity.HasIndex(c => c.Name).IsUnique();

                entity.HasOne(c => c.Region)
                      .WithMany(r => r.Countries)
                      .HasForeignKey(c => c.RegionId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AttackType>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Id).ValueGeneratedNever();
                entity.Property(a => a.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(a => a.Name).IsUnique();
            });

            modelBuilder.Entity<TargetType>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Id).ValueGeneratedNever();
                entity.Property(t => t.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(t => t.Name).IsUnique();
            });

            modelBuilder.Entity<PerpetratorGroup>(entity =>
            {
                entity.HasKey(g => g.Id);
                entity.Property(g => g.Id).ValueGeneratedOnAdd();
                entity.Property(g => g.Name).IsRequired().HasMaxLength(250);
                entity.HasIndex(g => g.Name).IsUnique();
            });

            modelBuilder.Entity<Incident>(entity =>
            {
                entity.HasKey(i => i.EventId);
                entity.Property(i => i.EventId).ValueGeneratedNever();
                entity.Property(i => i.ApproxDate).HasMaxLength(100);

                entity.HasIndex(i => i.Year);
                entity.HasIndex(i => i.CountryId);

                entity.HasOne(i => i.Country)
                      .WithMany(c => c.Incidents)
                      .HasForeignKey(i => i.CountryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.AttackType)
                      .WithMany(a => a.Incidents)
                      .HasForeignKey(i => i.AttackTypeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.TargetType)
                      .WithMany(t => t.Incidents)
                      .HasForeignKey(i => i.TargetTypeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.Group)
                      .WithMany(g => g.Incidents)
                      .HasForeignKey(i => i.GroupId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}