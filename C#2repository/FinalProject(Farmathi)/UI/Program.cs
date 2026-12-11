using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Services;
using Services.Interfaces;

namespace UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        ApplicationConfiguration.Initialize();

        var dbPath = Path.Combine(AppContext.BaseDirectory, "pharmacy_network.db");
        var seedFolderPath = Path.Combine(AppContext.BaseDirectory, "SeedData");
        var connectionString = $"Data Source={dbPath}";

        var services = new ServiceCollection();
        services.AddPharmacyServices(connectionString);
        services.AddTransient<Form1>();

        using var serviceProvider = services.BuildServiceProvider();

        try
        {
            using var scope = serviceProvider.CreateScope();
            var dbSetup = scope.ServiceProvider.GetRequiredService<IDatabaseSetupService>();
            dbSetup.InitializeAsync(seedFolderPath).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка ініціалізації бази даних:\n{ex.Message}",
                "Помилка запуску",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        var mainForm = serviceProvider.GetRequiredService<Form1>();
        Application.Run(mainForm);
    }
}