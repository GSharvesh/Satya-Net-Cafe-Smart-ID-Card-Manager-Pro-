using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class ScannerManagerViewModel : BaseViewModel
{
    private readonly IScannerService _scanner;

    [ObservableProperty] private ObservableCollection<string> _scanners = new();
    [ObservableProperty] private string? _selectedScanner;
    [ObservableProperty] private int _dpi = 300;
    [ObservableProperty] private bool _colorMode = true;
    [ObservableProperty] private bool _autoCrop = true;
    [ObservableProperty] private bool _useAdf;
    [ObservableProperty] private BitmapImage? _scannedPreview;

    public ScannerManagerViewModel(IScannerService scanner)
    {
        _scanner = scanner;
    }

    [RelayCommand]
    public async Task LoadScannersAsync()
    {
        SetBusy(true, "Detecting scanners…");
        var list = await _scanner.GetAvailableScannersAsync();
        Scanners = new ObservableCollection<string>(list);
        SetBusy(false);
        StatusMessage = $"{Scanners.Count} scanner(s) found.";
    }

    [RelayCommand]
    public async Task ScanAsync()
    {
        if (string.IsNullOrEmpty(SelectedScanner)) { SetError("Select a scanner first."); return; }
        SetBusy(true, "Scanning…");
        var opts = new ScanOptions { Dpi = Dpi, ColorMode = ColorMode, AutoCrop = AutoCrop, UseAdf = UseAdf };
        var bytes = await _scanner.ScanAsync(SelectedScanner, opts);
        if (bytes.Length > 0)
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.StreamSource = new MemoryStream(bytes);
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.EndInit();
            bmp.Freeze();
            ScannedPreview = bmp;
            StatusMessage = "Scan complete.";
        }
        else SetError("Scan returned no data.");
        SetBusy(false);
    }
}
