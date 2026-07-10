using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SatyaIDPro.Application.Interfaces;

namespace SatyaIDPro.UI.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _auth;
    private readonly ILogger<LoginViewModel> _logger;

    public event Action? LoginSucceeded;

    [ObservableProperty] private string _username = "admin";
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _shopName = "SATYA ID PRO";

    public LoginViewModel(IAuthService auth, ILogger<LoginViewModel> logger)
    {
        _auth = auth;
        _logger = logger;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            SetError("Please enter username and password.");
            return;
        }

        SetBusy(true, "Signing in…");
        var user = await _auth.LoginAsync(Username, Password);
        SetBusy(false);

        if (user is null)
        {
            SetError("Invalid username or password.");
            return;
        }

        _logger.LogInformation("Login successful for {User}", Username);
        LoginSucceeded?.Invoke();
    }
}
