using Lab02.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lab02.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cabin> Cabins => Set<Cabin>();
        public DbSet<Guest> Guests => Set<Guest>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<AdditionalService> AdditionalServices => Set<AdditionalService>();
        public DbSet<StaffMember> StaffMembers => Set<StaffMember>();
        public DbSet<StaffTask> StaffTasks => Set<StaffTask>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Cabin)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CabinId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Guest)
                .WithMany(g => g.Bookings)
                .HasForeignKey(b => b.GuestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AdditionalService>()
                .HasOne(s => s.Booking)
                .WithMany(b => b.AdditionalServices)
                .HasForeignKey(s => s.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StaffTask>()
                .HasOne(t => t.StaffMember)
                .WithMany(m => m.Tasks)
                .HasForeignKey(t => t.StaffMemberId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StaffTask>()
                .HasOne(t => t.Cabin)
                .WithMany()
                .HasForeignKey(t => t.CabinId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cabin>()
                .HasIndex(c => c.Code)
                .IsUnique();

            modelBuilder.Entity<Guest>()
                .HasIndex(g => g.Phone)
                .IsUnique();
        }
    }
}