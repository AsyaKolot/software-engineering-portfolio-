using System;
using System.Collections.Generic;
using System.Linq;
using Lab02.Data.Seed;
using Lab02.Domain.Entities;
using Lab02.Domain.Interfaces;
using Lab02.Domain.Validation;
using Microsoft.EntityFrameworkCore;

namespace Lab02.Data.Services
{
    public class RecreationService : IRecreationService
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public RecreationService(string connectionString)
        {
            var builder = new DbContextOptionsBuilder<AppDbContext>();
            builder.UseSqlite(connectionString);
            _options = builder.Options;
        }

        private AppDbContext CreateContext() => new AppDbContext(_options);

        public void EnsureDatabaseReady()
        {
            using var context = CreateContext();
            context.Database.Migrate();
            DbInitializer.Seed(context);
            SyncAllCabinsAvailability(context);
        }

        private void SyncAllCabinsAvailability(AppDbContext context)
        {
            var cabins = context.Cabins.ToList();
            foreach (var cabin in cabins)
            {
                if (cabin.OperationalStatus == "Сушіння сауни" || cabin.OperationalStatus == "Прибирання")
                {
                    continue;
                }
                bool hasActiveBooking = context.Bookings.Any(b =>
                    b.CabinId == cabin.Id &&
                    (b.Status == "Підтверджено" || b.Status == "Заселено"));

                cabin.OperationalStatus = hasActiveBooking ? "Заброньовано" : "Доступний";
            }
            context.SaveChanges();
        }

        public List<Cabin> GetAllCabins()
        {
            using var context = CreateContext();
            return context.Cabins
                .AsNoTracking()
                .OrderBy(c => c.Code)
                .ToList();
        }

        public List<Cabin> GetBlockedOrUnavailableCabinsLinq()
        {
            using var context = CreateContext();
            return context.Cabins
                .AsNoTracking()
                .Where(c => c.OperationalStatus == "Сушіння сауни" || c.OperationalStatus == "Прибирання")
                .OrderBy(c => c.Code)
                .ToList();
        }

        public void AddCabin(Cabin cabin)
        {
            using var context = CreateContext();
            if (context.Cabins.Any(c => c.Code == cabin.Code))
            {
                throw new InvalidOperationException("Будиночок із таким кодом уже існує.");
            }
            context.Cabins.Add(cabin);
            context.SaveChanges();
        }

        public void UpdateCabin(Cabin cabin)
        {
            using var context = CreateContext();
            if (context.Cabins.Any(c => c.Code == cabin.Code && c.Id != cabin.Id))
            {
                throw new InvalidOperationException("Інший будиночок уже має такий код.");
            }
            context.Cabins.Update(cabin);
            context.SaveChanges();
        }

        public void DeleteCabin(int id)
        {
            using var context = CreateContext();
            if (context.Bookings.Any(b => b.CabinId == id))
            {
                throw new InvalidOperationException("Неможливо видалити будиночок, оскільки для нього існують бронювання.");
            }
            var entity = context.Cabins.Find(id);
            if (entity != null)
            {
                context.Cabins.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<Guest> GetAllGuests()
        {
            using var context = CreateContext();
            return context.Guests
                .AsNoTracking()
                .OrderBy(g => g.FullName)
                .ToList();
        }

        public void AddGuest(Guest guest)
        {
            using var context = CreateContext();
            if (context.Guests.Any(g => g.Phone == guest.Phone))
            {
                throw new InvalidOperationException("Гість із таким номером телефону вже зареєстрований.");
            }
            context.Guests.Add(guest);
            context.SaveChanges();
        }

        public void UpdateGuest(Guest guest)
        {
            using var context = CreateContext();
            if (context.Guests.Any(g => g.Phone == guest.Phone && g.Id != guest.Id))
            {
                throw new InvalidOperationException("Інший гість уже має цей номер телефону.");
            }
            context.Guests.Update(guest);
            context.SaveChanges();
        }

        public void DeleteGuest(int id)
        {
            using var context = CreateContext();
            if (context.Bookings.Any(b => b.GuestId == id))
            {
                throw new InvalidOperationException("Неможливо видалити гостя, у якого є бронювання.");
            }
            var entity = context.Guests.Find(id);
            if (entity != null)
            {
                context.Guests.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<Booking> GetAllBookings()
        {
            using var context = CreateContext();
            return context.Bookings
                .Include(b => b.Cabin)
                .Include(b => b.Guest)
                .AsNoTracking()
                .OrderByDescending(b => b.CheckInDate)
                .ToList();
        }

        public List<Booking> GetActiveBookingsWithSpecialRequestsLinq()
        {
            using var context = CreateContext();
            return context.Bookings
                .Include(b => b.Cabin)
                .Include(b => b.Guest)
                .AsNoTracking()
                .Where(b => b.Status != "Скасовано" && !string.IsNullOrWhiteSpace(b.SpecialRequests))
                .OrderBy(b => b.CheckInDate)
                .ToList();
        }

        public void SaveBooking(Booking booking, bool isNew)
        {
            using var context = CreateContext();
            var cabin = context.Cabins.Find(booking.CabinId);
            if (cabin == null)
            {
                throw new InvalidOperationException("Обраний будиночок не знайдено.");
            }

            BookingValidator.Validate(booking, cabin);

            if (booking.Status != "Скасовано" && booking.Status != "Завершено")
            {
                bool hasOverlap = context.Bookings.Any(b =>
                    b.Id != booking.Id &&
                    b.CabinId == booking.CabinId &&
                    b.Status != "Скасовано" &&
                    b.Status != "Завершено" &&
                    booking.CheckInDate.Date < b.CheckOutDate.Date &&
                    booking.CheckOutDate.Date > b.CheckInDate.Date);

                if (hasOverlap)
                {
                    throw new InvalidOperationException("Подвійне бронювання: обраний будиночок уже зайнятий на ці дати.");
                }
            }

            if (isNew)
            {
                context.Bookings.Add(booking);
            }
            else
            {
                context.Bookings.Update(booking);
            }

            context.SaveChanges();
            SyncAllCabinsAvailability(context);
        }

        public void DeleteBooking(int id)
        {
            using var context = CreateContext();
            var entity = context.Bookings.Find(id);
            if (entity != null)
            {
                context.Bookings.Remove(entity);
                context.SaveChanges();
                SyncAllCabinsAvailability(context);
            }
        }

        public List<AdditionalService> GetAllAdditionalServices()
        {
            using var context = CreateContext();
            return context.AdditionalServices
                .Include(s => s.Booking)
                .ThenInclude(b => b!.Cabin)
                .Include(s => s.Booking)
                .ThenInclude(b => b!.Guest)
                .AsNoTracking()
                .OrderByDescending(s => s.IssuedAt)
                .ToList();
        }

        public void AddAdditionalService(AdditionalService service)
        {
            using var context = CreateContext();
            context.AdditionalServices.Add(service);
            context.SaveChanges();
        }

        public void MarkServiceReturned(int id)
        {
            using var context = CreateContext();
            var entity = context.AdditionalServices.Find(id);
            if (entity != null)
            {
                entity.IsReturned = true;
                context.SaveChanges();
            }
        }

        public void DeleteAdditionalService(int id)
        {
            using var context = CreateContext();
            var entity = context.AdditionalServices.Find(id);
            if (entity != null)
            {
                context.AdditionalServices.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<StaffMember> GetAllStaff()
        {
            using var context = CreateContext();
            return context.StaffMembers
                .AsNoTracking()
                .OrderBy(s => s.Role)
                .ThenBy(s => s.FullName)
                .ToList();
        }

        public void AddStaffMember(StaffMember member)
        {
            using var context = CreateContext();
            context.StaffMembers.Add(member);
            context.SaveChanges();
        }

        public void UpdateStaffMember(StaffMember member)
        {
            using var context = CreateContext();
            context.StaffMembers.Update(member);
            context.SaveChanges();
        }

        public void DeleteStaffMember(int id)
        {
            using var context = CreateContext();
            var entity = context.StaffMembers.Find(id);
            if (entity != null)
            {
                context.StaffMembers.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<StaffTask> GetAllStaffTasks()
        {
            using var context = CreateContext();
            return context.StaffTasks
                .Include(t => t.StaffMember)
                .Include(t => t.Cabin)
                .AsNoTracking()
                .OrderBy(t => t.ScheduledTime)
                .ToList();
        }

        public void AddStaffTask(StaffTask task)
        {
            using var context = CreateContext();
            context.StaffTasks.Add(task);
            context.SaveChanges();
        }

        public void CompleteStaffTask(int id)
        {
            using var context = CreateContext();
            var entity = context.StaffTasks.Find(id);
            if (entity != null)
            {
                entity.Status = "Виконано";
                context.SaveChanges();
            }
        }

        public void DeleteStaffTask(int id)
        {
            using var context = CreateContext();
            var entity = context.StaffTasks.Find(id);
            if (entity != null)
            {
                context.StaffTasks.Remove(entity);
                context.SaveChanges();
            }
        }
    }
}