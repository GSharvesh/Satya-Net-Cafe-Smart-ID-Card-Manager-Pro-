using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SatyaIDPro.Application.Interfaces;
using System.Collections.ObjectModel;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class PrinterManagerViewModel : BaseViewModel
{
    private readonly IPrintService _printing;

    [ObservableProperty] private ObservableCollection<string> _printers = new();
    [ObservableProperty] private string? _selectedPrinter;
    [ObservableProperty] private int _dpi = 300;
    [ObservableProperty] private bool _isLandscape;
    [ObservableProperty] private string _paperSize = "A4";
    [ObservableProperty] private double _marginMm = 3.0;

    public PrinterManagerViewModel(IPrintService printing)
    {
        _printing = printing;
    }

    [RelayCommand]
    public async Task LoadPrintersAsync()
    {
        SetBusy(true, "Detecting printers…");
        var list = await _printing.GetAvailablePrintersAsync();
        Printers = new ObservableCollection<string>(list);
        SetBusy(false);
        StatusMessage = $"{Printers.Count} printer(s) found.";
    }

    [RelayCommand]
    public async Task TestPrintAsync()
    {
        if (string.IsNullOrEmpty(SelectedPrinter)) { SetError("Select a printer first."); return; }
        SetBusy(true, "Sending test page…");
        var ok = await _printing.TestPrintAsync(SelectedPrinter);
        SetBusy(false);
        StatusMessage = ok ? "Test page sent." : "Test print failed.";
    }
}
