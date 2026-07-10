using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;
using System.Collections.ObjectModel;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class HistoryViewModel : BaseViewModel
{
    private readonly PrintJobRepository _jobs;
    private readonly IPrintService _printing;

    [ObservableProperty] private ObservableCollection<PrintJob> _jobs2 = new();
    [ObservableProperty] private PrintJob? _selectedJob;
    [ObservableProperty] private DateTime _filterFrom = DateTime.Today.AddDays(-30);
    [ObservableProperty] private DateTime _filterTo = DateTime.Today;
    [ObservableProperty] private int _totalCount;

    public HistoryViewModel(PrintJobRepository jobs, IPrintService printing)
    {
        _jobs = jobs;
        _printing = printing;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        SetBusy(true, "Loading history…");
        var list = await _jobs.GetByDateRangeAsync(FilterFrom, FilterTo.AddDays(1));
        Jobs2 = new ObservableCollection<PrintJob>(list);
        TotalCount = Jobs2.Count;
        SetBusy(false);
    }

    [RelayCommand]
    public async Task ReprintAsync()
    {
        if (SelectedJob is null) return;
        SetBusy(true, "Re-printing…");
        var printers = (await _printing.GetAvailablePrintersAsync()).ToList();
        if (printers.Count == 0) { SetError("No printer found."); return; }
        var opts = new Application.DTOs.PrintOptions { PrinterName = printers[0] };
        await _printing.PrintJobAsync(SelectedJob, opts);
        SetBusy(false);
        StatusMessage = "Re-printed successfully.";
    }

    [RelayCommand]
    public async Task DeleteSelectedAsync()
    {
        if (SelectedJob is null) return;
        await _jobs.DeleteAsync(SelectedJob.Id);
        Jobs2.Remove(SelectedJob);
        TotalCount = Jobs2.Count;
        SelectedJob = null;
    }
}
