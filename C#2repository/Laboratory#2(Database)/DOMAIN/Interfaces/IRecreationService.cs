using System.Collections.Generic;
using Lab02.Domain.Entities;

namespace Lab02.Domain.Interfaces
{
    public interface IRecreationService
    {
        void EnsureDatabaseReady();

        List<Cabin> GetAllCabins();
        List<Cabin> GetBlockedOrUnavailableCabinsLinq();
        void AddCabin(Cabin cabin);
        void UpdateCabin(Cabin cabin);
        void DeleteCabin(int id);

        List<Guest> GetAllGuests();
        void AddGuest(Guest guest);
        void UpdateGuest(Guest guest);
        void DeleteGuest(int id);

        List<Booking> GetAllBookings();
        List<Booking> GetActiveBookingsWithSpecialRequestsLinq();
        void SaveBooking(Booking booking, bool isNew);
        void DeleteBooking(int id);

        List<AdditionalService> GetAllAdditionalServices();
        void AddAdditionalService(AdditionalService service);
        void MarkServiceReturned(int id);
        void DeleteAdditionalService(int id);

        List<StaffMember> GetAllStaff();
        void AddStaffMember(StaffMember member);
        void UpdateStaffMember(StaffMember member);
        void DeleteStaffMember(int id);

        List<StaffTask> GetAllStaffTasks();
        void AddStaffTask(StaffTask task);
        void CompleteStaffTask(int id);
        void DeleteStaffTask(int id);
    }
}