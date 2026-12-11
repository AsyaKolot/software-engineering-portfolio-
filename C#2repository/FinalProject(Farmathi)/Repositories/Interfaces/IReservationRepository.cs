using Data.Entities;

namespace Repositories.Interfaces;

public interface IReservationRepository
{
    Task<List<Reservation>> GetReservationsByPharmacyAsync(int pharmacyId);
    Task<Reservation?> GetReservationByIdAsync(int reservationId);
    Task AddReservationAsync(Reservation reservation);
    Task<Status?> GetStatusByNameAsync(string name);
    Task<List<Status>> GetAllStatusesAsync();
    void DeleteReservation(Reservation reservation);
}