using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Database;
using SatyaIDPro.Imaging;
using SatyaIDPro.Infrastructure;
using SatyaIDPro.Printing;
using SatyaIDPro.Scanner;
using SatyaIDPro.Services;
using SatyaIDPro.Services.OCR;
using SatyaIDPro.Services.QRCode;using SatyaIDPro.UI.ViewModels;
using SatyaIDPro.UI.ViewModels.Pages;
using SatyaIDPro.UI.Views;
using System.IO;

namespace SatyaIDPro.UI;

public partial class App
{
    private IHost? _host;

    protected override async void OnStartup(System.Windows.StartupEventArgs e)
    {
        // Catch any unhandled exception and show it in a message box
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            var msg = args.ExceptionObject?.ToString() ?? "Unknown error";
            System.Windows.MessageBox.Show(msg[..Math.Min(600, msg.Length)],
                "SATYA ID PRO – Fatal Error");
        };

        base.OnStartup(e);

        try
        {
            var appData  = Path.Combine(Environment.GetFolderPath(
                               Environment.SpecialFolder.LocalApplicationData), "SatyaIDPro");
            Directory.CreateDirectory(appData);

            var dbPath   = Path.Combine(appData, "SatyaIDPro.db");
            var logPath  = Path.Combine(appData, "Logs", "log-.txt");
            var tessData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");

            // Serilog
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Debug()
                .WriteTo.File(logPath, rollingInterval: RollingInterval.Day,
                              retainedFileCountLimit: 14)
                .CreateLogger();

            // DI Host
            _host = Host.CreateDefaultBuilder()
                .UseSerilog()
                .ConfigureServices((_, services) =>
                {
                    services.AddInfrastructure(dbPath);

                    services.AddScoped<QRCodeService>();
                    services.AddScoped<PdfConversionService>();
                    // Tesseract OCR optional — null if tessdata folder missing
                    services.AddScoped<TesseractOcrService?>(sp =>
                    {
                        if (!Directory.Exists(tessData) ||
                            !Directory.EnumerateFiles(tessData, "*.traineddata").Any())
                            return null;
                        try { return new TesseractOcrService(tessData, sp.GetRequiredService<ILogger<TesseractOcrService>>()); }
                        catch { return null; }
                    });
                    services.AddScoped<IDocumentDetectionService>(sp =>
                        new DocumentDetectionService(
                            sp.GetRequiredService<QRCodeService>(),
                            sp.GetRequiredService<PdfConversionService>(),
                            sp.GetRequiredService<ILogger<DocumentDetectionService>>(),
                            sp.GetService<TesseractOcrService>()));
                    services.AddScoped<IImageProcessingService, ImageProcessingService>();
                    services.AddScoped<IPrintService, PrintService>();
                    services.AddScoped<IScannerService, ScannerService>();

                    services.AddTransient<LoginViewModel>();
                    services.AddTransient<MainViewModel>();
                    services.AddTransient<DashboardViewModel>();
                    services.AddTransient<AadhaarViewModel>();
                    services.AddTransient<PanViewModel>();
                    services.AddTransient<VoterIdViewModel>();
                    services.AddTransient<DrivingLicenceViewModel>();
                    services.AddTransient<PassportViewModel>();
                    services.AddTransient<HealthCardViewModel>();
                    services.AddTransient<AyushmanViewModel>();
                    services.AddTransient<AbhaViewModel>();
                    services.AddTransient<EShramViewModel>();
                    services.AddTransient<CustomCardViewModel>();
                    services.AddTransient<CustomerDatabaseViewModel>();
                    services.AddTransient<HistoryViewModel>();
                    services.AddTransient<PrinterManagerViewModel>();
                    services.AddTransient<ScannerManagerViewModel>();
                    services.AddTransient<SettingsViewModel>();
                    services.AddTransient<ReportsViewModel>();
                    services.AddTransient<BackupViewModel>();
                    services.AddTransient<UserManagementViewModel>();

                    services.AddSingleton<MainWindow>();
                })
                .Build();

            await _host.StartAsync();

            // Run EF migrations (creates DB + seeds admin user on first run)
            using (var scope = _host.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<SatyaDbContext>();
                await db.Database.MigrateAsync();
            }

            // ── Skip Login — open MainWindow directly ──────────────────
            var mainWin = _host.Services.GetRequiredService<MainWindow>();
            mainWin.Show();
        }
        catch (Exception ex)
        {
            var crashLog = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SatyaIDPro", "startup_crash.log");
            Directory.CreateDirectory(Path.GetDirectoryName(crashLog)!);
            File.WriteAllText(crashLog, ex.ToString());

            System.Windows.MessageBox.Show(
                $"Startup error:\n\n{ex.Message}\n\nFull log: {crashLog}",
                "SATYA ID PRO – Startup Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
            Shutdown(-1);
        }
    }

    protected override async void OnExit(System.Windows.ExitEventArgs e)
    {
        if (_host is not null) { await _host.StopAsync(); _host.Dispose(); }
        Log.CloseAndFlush();
        base.OnExit(e);
    }
}
