using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SatyaIDPro.Application.Interfaces;

namespace SatyaIDPro.UI.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _auth;
    private readonly ILogger<LoginViewModel> _logger;

    /// <summary>Fired on the UI thread when login succeeds.</summary>
    public event Action? LoginSucceeded;

    [ObservableProperty] private string _username = "admin";
    [ObservableProperty] private string _password = string.Empty;

    public LoginViewModel(IAuthService auth, ILogger<LoginViewModel> logger)
    {
        _auth = auth;
        _logger = logger;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        // Clear previous errors
        HasError = false;
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Username))
        {
            SetError("Please enter your username.");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            SetError("Please enter your password.");
            return;
        }

        SetBusy(true, "Signing in…");

        try
        {
            var user = await _auth.LoginAsync(Username, Password);

            SetBusy(false);

            if (user is null)
            {
                SetError("Incorrect username or password. Try: admin / admin123");
                return;
            }

            _logger.LogInformation("Login OK for {User}", Username);

            // Dispatch back to UI thread — required for window operations
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                LoginSucceeded?.Invoke();
            });
        }
        catch (Exception ex)
        {
            SetBusy(false);
            SetError($"Login error: {ex.Message}");
            _logger.LogError(ex, "Login exception");
        }
    }
}
