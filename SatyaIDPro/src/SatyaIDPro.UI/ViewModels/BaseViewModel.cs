using CommunityToolkit.Mvvm.ComponentModel;

namespace SatyaIDPro.UI.ViewModels;

/// <summary>Base view-model providing INotifyPropertyChanged via CommunityToolkit.Mvvm.</summary>
public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _hasError;
    [ObservableProperty] private string _errorMessage = string.Empty;

    protected void SetBusy(bool busy, string message = "")
    {
        IsBusy = busy;
        StatusMessage = message;
        if (!busy) HasError = false;
    }

    protected void SetError(string message)
    {
        HasError = true;
        ErrorMessage = message;
        IsBusy = false;
    }
}
