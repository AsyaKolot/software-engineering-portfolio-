using Data;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class ReservationRepository : IReservationRepository
{
    private readonly PharmacyDbContext _context;
    public ReservationRepository(PharmacyDbContext context) => _context = context;

    public Task<List<Reservation>> GetReservationsByPharmacyAsync(int pharmacyId)
    {
        return _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Medication)
            .Include(r => r.Product)
            .Include(r => r.Status)
            .Where(r => r.PharmacyId == pharmacyId)
            .OrderByDescending(r => r.ReservationDatetime)
            .ToListAsync();
    }

    public Task<Reservation?> GetReservationByIdAsync(int reservationId)
    {
        return _context.Reservations
            .Include(r => r.Medication)
            .Include(r => r.Product)
            .Include(r => r.Status)
            .FirstOrDefaultAsync(r => r.ReservationId == reservationId);
    }

    public async Task AddReservationAsync(Reservation reservation) =>
        await _context.Reservations.AddAsync(reservation);

    public Task<Status?> GetStatusByNameAsync(string name) =>
        _context.Statuses.FirstOrDefaultAsync(s => s.StatusName.ToLower() == name.ToLower());

    public Task<List<Status>> GetAllStatusesAsync() =>
        _context.Statuses.ToListAsync();

    public void DeleteReservation(Reservation reservation) =>
        _context.Reservations.Remove(reservation);
}