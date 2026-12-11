namespace Services.Interfaces;

public interface IDatabaseSetupService
{
    Task InitializeAsync(string seedFolderPath);
}