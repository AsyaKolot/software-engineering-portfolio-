using System;
using System.IO;
using System.Windows.Forms;
using Lab02.Data.Services;

namespace UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "recreation_base.db");
            string connectionString = $"Data Source={dbPath}";

            var service = new RecreationService(connectionString);
            service.EnsureDatabaseReady();

            Application.Run(new MainForm(service));
        }
    }}