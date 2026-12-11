using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repositories.Implementations;
using Repositories.Interfaces;
using Services.Implementations;
using Services.Interfaces;

namespace Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddPharmacyServices(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<PharmacyDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IMedicationRepository, MedicationRepository>();
        services.AddScoped<IStockRepository, StockRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<ISupplyRepository, SupplyRepository>();

        services.AddScoped<IDatabaseSetupService, DatabaseSetupService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<ISalesService, SalesService>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<ISupplyService, SupplyService>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}