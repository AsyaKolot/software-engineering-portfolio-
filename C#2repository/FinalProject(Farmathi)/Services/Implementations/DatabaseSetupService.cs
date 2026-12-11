using Data;
using Data.Import;
using Services.Interfaces;

namespace Services.Implementations;

public class DatabaseSetupService : IDatabaseSetupService
{
    private readonly PharmacyDbContext _context;
    public DatabaseSetupService(PharmacyDbContext context) => _context = context;

    public Task InitializeAsync(string seedFolderPath) =>
        DbInitializer.SeedAsync(_context, seedFolderPath);
}