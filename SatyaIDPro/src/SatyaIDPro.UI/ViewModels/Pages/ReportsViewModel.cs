using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SatyaIDPro.Application.Interfaces;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class ReportsViewModel : BaseViewModel
{
    private readonly IReportingService _reporting;

    [ObservableProperty] private DateTime _selectedDate = DateTime.Today;
    [ObservableProperty] private int _selectedMonth = DateTime.Today.Month;
    [ObservableProperty] private int _selectedYear = DateTime.Today.Year;

    public ReportsViewModel(IReportingService reporting) => _reporting = reporting;

    [RelayCommand]
    public async Task ExportDailyAsync()
    {
        SetBusy(true, "Generating daily report…");
        var bytes = await _reporting.GenerateDailyReportPdfAsync(SelectedDate);
        SaveFile(bytes, $"DailyReport_{SelectedDate:yyyyMMdd}.txt");
        SetBusy(false);
    }

    [RelayCommand]
    public async Task ExportMonthlyAsync()
    {
        SetBusy(true, "Generating monthly report…");
        var bytes = await _reporting.GenerateMonthlyReportPdfAsync(SelectedYear, SelectedMonth);
        SaveFile(bytes, $"MonthlyReport_{SelectedYear}_{SelectedMonth:00}.txt");
        SetBusy(false);
    }

    private void SaveFile(byte[] data, string defaultName)
    {
        var dlg = new SaveFileDialog { FileName = defaultName, Filter = "Text|*.txt|All|*.*" };
        if (dlg.ShowDialog() != true) return;
        File.WriteAllBytes(dlg.FileName, data);
        StatusMessage = $"Saved: {dlg.FileName}";
    }
}
