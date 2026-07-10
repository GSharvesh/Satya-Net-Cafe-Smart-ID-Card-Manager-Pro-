using Microsoft.Extensions.Logging;
using SatyaIDPro.Application.Interfaces;
using System.IO.Compression;

namespace SatyaIDPro.Infrastructure.Services;

public class BackupService : IBackupService
{
    private readonly string _dbPath;
    private readonly ILogger<BackupService> _logger;

    public BackupService(string dbPath, ILogger<BackupService> logger)
    {
        _dbPath = dbPath;
        _logger = logger;
    }

    public async Task<string> CreateBackupAsync(string destinationFolder, CancellationToken ct = default)
    {
        Directory.CreateDirectory(destinationFolder);
        var zip = Path.Combine(destinationFolder, $"SatyaIDPro_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
        await Task.Run(() =>
        {
            using var archive = ZipFile.Open(zip, ZipArchiveMode.Create);
            if (File.Exists(_dbPath))
                archive.CreateEntryFromFile(_dbPath, Path.GetFileName(_dbPath));
        }, ct);
        _logger.LogInformation("Backup created at {Path}", zip);
        return zip;
    }

    public async Task RestoreBackupAsync(string backupFilePath, CancellationToken ct = default)
    {
        if (!File.Exists(backupFilePath)) throw new FileNotFoundException("Backup not found.", backupFilePath);
        await Task.Run(() => ZipFile.ExtractToDirectory(backupFilePath, AppDomain.CurrentDomain.BaseDirectory, true), ct);
        _logger.LogInformation("Backup restored from {Path}", backupFilePath);
    }

    public Task<IEnumerable<string>> ListBackupsAsync(string folder, CancellationToken ct = default)
    {
        if (!Directory.Exists(folder)) return Task.FromResult(Enumerable.Empty<string>());
        var files = Directory.GetFiles(folder, "SatyaIDPro_Backup_*.zip").OrderByDescending(f => f);
        return Task.FromResult<IEnumerable<string>>(files);
    }
}
