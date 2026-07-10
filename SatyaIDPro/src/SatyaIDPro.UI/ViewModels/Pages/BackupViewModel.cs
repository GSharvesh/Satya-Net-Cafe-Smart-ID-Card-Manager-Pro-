using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SatyaIDPro.Application.Interfaces;
using System.Collections.ObjectModel;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class BackupViewModel : BaseViewModel
{
    private readonly IBackupService _backup;

    [ObservableProperty] private ObservableCollection<string> _backupFiles = new();
    [ObservableProperty] private string? _selectedBackup;
    [ObservableProperty] private string _backupFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SatyaIDPro", "Backups");

    public BackupViewModel(IBackupService backup) => _backup = backup;

    [RelayCommand]
    public async Task CreateBackupAsync()
    {
        SetBusy(true, "Creating backup…");
        var path = await _backup.CreateBackupAsync(BackupFolder);
        StatusMessage = $"Backup created: {Path.GetFileName(path)}";
        await LoadBackupsAsync();
        SetBusy(false);
    }

    [RelayCommand]
    public async Task RestoreAsync()
    {
        if (string.IsNullOrEmpty(SelectedBackup)) { SetError("Select a backup file first."); return; }
        SetBusy(true, "Restoring backup…");
        await _backup.RestoreBackupAsync(SelectedBackup);
        StatusMessage = "Restore complete. Please restart the application.";
        SetBusy(false);
    }

    [RelayCommand]
    public async Task LoadBackupsAsync()
    {
        var files = await _backup.ListBackupsAsync(BackupFolder);
        BackupFiles = new ObservableCollection<string>(files);
    }

    [RelayCommand]
    public void BrowseFolder()
    {
        var dlg = new OpenFileDialog
        {
            Title = "Select backup folder",
            CheckFileExists = false,
            CheckPathExists = true,
            FileName = "Select Folder"
        };
        if (dlg.ShowDialog() == true)
            BackupFolder = Path.GetDirectoryName(dlg.FileName) ?? BackupFolder;
    }
}
