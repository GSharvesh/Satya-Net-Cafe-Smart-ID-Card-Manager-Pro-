using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Domain.Interfaces;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class SettingsViewModel : BaseViewModel
{
    private readonly IRepository<AppSettings> _settingsRepo;
    private readonly ILogger<SettingsViewModel> _logger;

    [ObservableProperty] private AppSettings _settings = new();
    [ObservableProperty] private string[] _themes = { "Light", "Dark" };
    [ObservableProperty] private string[] _languages = { "en-IN", "te-IN", "hi-IN", "ta-IN", "kn-IN", "ml-IN" };

    public SettingsViewModel(IRepository<AppSettings> settingsRepo, ILogger<SettingsViewModel> logger)
    {
        _settingsRepo = settingsRepo;
        _logger = logger;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        var s = await _settingsRepo.GetByIdAsync(1);
        Settings = s ?? new AppSettings();
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        SetBusy(true, "Saving settings…");
        try
        {
            var existing = await _settingsRepo.GetByIdAsync(1);
            if (existing is not null)
                await _settingsRepo.UpdateAsync(Settings);
            else
                await _settingsRepo.AddAsync(Settings);
            StatusMessage = "Settings saved.";
            _logger.LogInformation("Settings saved.");
        }
        catch (Exception ex) { SetError(ex.Message); }
        finally { SetBusy(false); }
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        Settings.Theme = Settings.Theme == AppTheme.Light ? AppTheme.Dark : AppTheme.Light;
    }
}
