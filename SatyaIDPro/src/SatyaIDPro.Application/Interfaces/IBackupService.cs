namespace SatyaIDPro.Application.Interfaces;

public interface IBackupService
{
    Task<string> CreateBackupAsync(string destinationFolder, CancellationToken ct = default);
    Task RestoreBackupAsync(string backupFilePath, CancellationToken ct = default);
    Task<IEnumerable<string>> ListBackupsAsync(string folder, CancellationToken ct = default);
}
