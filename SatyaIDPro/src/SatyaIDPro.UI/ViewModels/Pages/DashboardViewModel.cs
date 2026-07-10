using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class DashboardViewModel : BaseViewModel
{
    private readonly IReportingService _reporting;

    [ObservableProperty] private DashboardStats? _stats;
    [ObservableProperty] private string _welcomeMessage = $"Good {Greeting()}, Operator!";

    public DashboardViewModel(IReportingService reporting)
    {
        _reporting = reporting;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        SetBusy(true, "Loading dashboard…");
        try
        {
            Stats = await _reporting.GetDashboardStatsAsync();
        }
        catch (Exception ex)
        {
            SetError(ex.Message);
        }
        finally { SetBusy(false); }
    }

    private static string Greeting()
    {
        var h = DateTime.Now.Hour;
        return h < 12 ? "Morning" : h < 17 ? "Afternoon" : "Evening";
    }
}
