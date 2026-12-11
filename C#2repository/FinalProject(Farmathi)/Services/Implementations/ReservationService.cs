using Data.Entities;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations;

public class ReservationService : IReservationService
{
    private readonly IStockRepository _stockRepo;
    private readonly IReservationRepository _reservationRepo;
    private readonly ISalesService _salesService;
    private readonly IUnitOfWork _uow;

    public ReservationService(
        IStockRepository stockRepo,
        IReservationRepository reservationRepo,
        ISalesService salesService,
        IUnitOfWork uow)
    {
        _stockRepo = stockRepo;
        _reservationRepo = reservationRepo;
        _salesService = salesService;
        _uow = uow;
    }

    public async Task<List<ReservationListItemDto>> GetPharmacyReservationsAsync(int pharmacyId)
    {
        var list = await _reservationRepo.GetReservationsByPharmacyAsync(pharmacyId);
        return list.Select(r => new ReservationListItemDto
        {
            ReservationId = r.ReservationId,
            ItemName = r.Medication?.TradeName ?? r.Product?.ProductName ?? "Невідомий товар",
            CustomerInfo = r.Customer != null ? $"{r.Customer.CardNumber} ({r.Customer.Phone})" : "Гість",
            CreatedAt = r.ReservationDatetime,
            ExpiresAt = r.ExpiryDatetime,
            StatusId = r.StatusId,
            StatusName = r.Status?.StatusName ?? "Невідомо"
        }).ToList();
    }

    public async Task<List<LookupItemDto>> GetStatusesAsync()
    {
        var list = await _reservationRepo.GetAllStatusesAsync();
        return list.Select(s => new LookupItemDto(s.StatusId, s.StatusName)).ToList();
    }

    public async Task CreateReservationAsync(CreateReservationDto request)
    {
        var stock = await _stockRepo.GetStockItemAsync(request.PharmacyId, request.MedicationId, request.ProductId);
        if (stock == null || stock.Quantity < 1)
            throw new InvalidOperationException("Товар відсутній на складі цієї аптеки — бронювання неможливе.");

        var activeStatus = await _reservationRepo.GetStatusByNameAsync("Активне")
            ?? throw new InvalidOperationException("У довіднику статусів не знайдено статус 'Активне'.");

        var reservation = new Reservation
        {
            PharmacyId = request.PharmacyId,
            CustomerId = request.CustomerId,
            MedicationId = request.MedicationId,
            ProductId = request.ProductId,
            ReservationDatetime = DateTime.Now,
            ExpiryDatetime = DateTime.Now.AddHours(request.HoursValid),
            StatusId = activeStatus.StatusId
        };

        await _reservationRepo.AddReservationAsync(reservation);
        await _uow.SaveChangesAsync();
    }

    public async Task UpdateReservationAsync(UpdateReservationDto dto)
    {
        var res = await _reservationRepo.GetReservationByIdAsync(dto.ReservationId)
            ?? throw new InvalidOperationException("Бронювання не знайдено.");
        res.StatusId = dto.StatusId;
        res.ExpiryDatetime = dto.ExpiryDatetime;
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteReservationAsync(int reservationId)
    {
        var res = await _reservationRepo.GetReservationByIdAsync(reservationId)
            ?? throw new InvalidOperationException("Бронювання не знайдено.");
        _reservationRepo.DeleteReservation(res);
        await _uow.SaveChangesAsync();
    }

    public async Task<SaleReceiptDto> RedeemReservationAsync(int reservationId)
    {
        var reservation = await _reservationRepo.GetReservationByIdAsync(reservationId)
            ?? throw new InvalidOperationException("Бронювання не знайдено.");

        if (reservation.Status?.StatusName != "Активне")
            throw new InvalidOperationException($"Неможливо викупити бронь зі статусом '{reservation.Status?.StatusName}'.");

        if (reservation.ExpiryDatetime < DateTime.Now)
            throw new InvalidOperationException("Термін дії бронювання вже минув. Скасуйте його та оформіть звичайний продаж.");

        var completedStatus = await _reservationRepo.GetStatusByNameAsync("Виконане")
            ?? throw new InvalidOperationException("Не знайдено статус 'Виконане'.");

        var receipt = await _salesService.ProcessSaleAsync(new CreateSaleDto
        {
            PharmacyId = reservation.PharmacyId,
            CustomerId = reservation.CustomerId,
            MedicationId = reservation.MedicationId,
            ProductId = reservation.ProductId,
            Quantity = 1
        });

        reservation.StatusId = completedStatus.StatusId;
        await _uow.SaveChangesAsync();

        return receipt;
    }

    public async Task CancelReservationAsync(int reservationId)
    {
        var reservation = await _reservationRepo.GetReservationByIdAsync(reservationId)
            ?? throw new InvalidOperationException("Бронювання не знайдено.");

        var cancelledStatus = await _reservationRepo.GetStatusByNameAsync("Скасоване")
            ?? throw new InvalidOperationException("Не знайдено статус 'Скасоване'.");

        reservation.StatusId = cancelledStatus.StatusId;
        await _uow.SaveChangesAsync();
    }
}