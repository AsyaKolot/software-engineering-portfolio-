using Services.DTOs;

namespace Services.Interfaces;

public interface IReservationService
{
    Task<List<ReservationListItemDto>> GetPharmacyReservationsAsync(int pharmacyId);
    Task<List<LookupItemDto>> GetStatusesAsync();
    Task CreateReservationAsync(CreateReservationDto request);
    Task UpdateReservationAsync(UpdateReservationDto dto);
    Task DeleteReservationAsync(int reservationId);
    Task<SaleReceiptDto> RedeemReservationAsync(int reservationId);
    Task CancelReservationAsync(int reservationId);
}