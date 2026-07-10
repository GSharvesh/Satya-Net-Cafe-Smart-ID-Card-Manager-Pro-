using SatyaIDPro.Domain.Enums;

namespace SatyaIDPro.Domain.Entities;

/// <summary>Persistent application settings (single-row table).</summary>
public class AppSettings
{
    public int Id { get; set; } = 1;
    public AppTheme Theme { get; set; } = AppTheme.Light;
    public string Language { get; set; } = "en-IN";
    public string DefaultPrinterName { get; set; } = string.Empty;
    public string DefaultScannerName { get; set; } = string.Empty;
    public int PrintDpi { get; set; } = 300;
    public bool AutoBackup { get; set; } = true;
    public string BackupFolderPath { get; set; } = string.Empty;
    public string LicenseKey { get; set; } = string.Empty;
    public string OperatorName { get; set; } = "Operator";
    public string ShopName { get; set; } = "Satya Digital Services";
    public bool ShowRulers { get; set; } = true;
    public bool SnapToGrid { get; set; } = true;
    public bool ShowSafeMargin { get; set; } = true;
}
