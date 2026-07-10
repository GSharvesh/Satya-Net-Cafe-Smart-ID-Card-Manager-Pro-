using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.UI.ViewModels.Pages;

namespace SatyaIDPro.UI.ViewModels;

/// <summary>Shell view-model — manages left-nav and current page.</summary>
public partial class MainViewModel : BaseViewModel
{
    private readonly IAuthService _auth;
    private readonly DashboardViewModel _dashboard;
    private readonly AadhaarViewModel _aadhaar;
    private readonly PanViewModel _pan;
    private readonly VoterIdViewModel _voter;
    private readonly DrivingLicenceViewModel _dl;
    private readonly PassportViewModel _passport;
    private readonly HealthCardViewModel _health;
    private readonly AyushmanViewModel _ayushman;
    private readonly AbhaViewModel _abha;
    private readonly EShramViewModel _eshram;
    private readonly CustomCardViewModel _custom;
    private readonly CustomerDatabaseViewModel _customers;
    private readonly HistoryViewModel _history;
    private readonly PrinterManagerViewModel _printer;
    private readonly ScannerManagerViewModel _scanner;
    private readonly SettingsViewModel _settings;
    private readonly ReportsViewModel _reports;
    private readonly BackupViewModel _backup;
    private readonly UserManagementViewModel _users;

    [ObservableProperty] private BaseViewModel _currentPage;
    [ObservableProperty] private string _currentPageTitle = "Dashboard";
    [ObservableProperty] private string _operatorName = "Operator";
    [ObservableProperty] private string _currentTime = DateTime.Now.ToString("HH:mm");

    public MainViewModel(
        IAuthService auth,
        DashboardViewModel dashboard,
        AadhaarViewModel aadhaar,
        PanViewModel pan,
        VoterIdViewModel voter,
        DrivingLicenceViewModel dl,
        PassportViewModel passport,
        HealthCardViewModel health,
        AyushmanViewModel ayushman,
        AbhaViewModel abha,
        EShramViewModel eshram,
        CustomCardViewModel custom,
        CustomerDatabaseViewModel customers,
        HistoryViewModel history,
        PrinterManagerViewModel printer,
        ScannerManagerViewModel scanner,
        SettingsViewModel settings,
        ReportsViewModel reports,
        BackupViewModel backup,
        UserManagementViewModel users)
    {
        _auth = auth;
        _dashboard = dashboard; _aadhaar = aadhaar; _pan = pan;
        _voter = voter; _dl = dl; _passport = passport;
        _health = health; _ayushman = ayushman; _abha = abha; _eshram = eshram;
        _custom = custom; _customers = customers; _history = history;
        _printer = printer; _scanner = scanner; _settings = settings;
        _reports = reports; _backup = backup; _users = users;
        _currentPage = dashboard;

        if (auth.CurrentUser is not null) OperatorName = auth.CurrentUser.Username;

        var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
        timer.Tick += (_, _) => CurrentTime = DateTime.Now.ToString("HH:mm");
        timer.Start();
    }

    [RelayCommand] void NavigateDashboard()      => Navigate(_dashboard,  "Dashboard");
    [RelayCommand] void NavigateAadhaar()        => Navigate(_aadhaar,   "Aadhaar Card");
    [RelayCommand] void NavigatePan()            => Navigate(_pan,        "PAN Card");
    [RelayCommand] void NavigateVoter()          => Navigate(_voter,      "Voter ID");
    [RelayCommand] void NavigateDrivingLicence() => Navigate(_dl,         "Driving Licence");
    [RelayCommand] void NavigatePassport()       => Navigate(_passport,   "Passport");
    [RelayCommand] void NavigateHealth()         => Navigate(_health,     "Health Card");
    [RelayCommand] void NavigateAyushman()       => Navigate(_ayushman,   "Ayushman Card");
    [RelayCommand] void NavigateAbha()           => Navigate(_abha,       "ABHA Card");
    [RelayCommand] void NavigateEShram()         => Navigate(_eshram,     "E-Shram Card");
    [RelayCommand] void NavigateCustomCard()     => Navigate(_custom,     "Custom PVC Card");
    [RelayCommand] void NavigateCustomers()      => Navigate(_customers,  "Customer Database");
    [RelayCommand] void NavigateHistory()        => Navigate(_history,    "Print History");
    [RelayCommand] void NavigatePrinterManager() => Navigate(_printer,    "Printer Manager");
    [RelayCommand] void NavigateScannerManager() => Navigate(_scanner,    "Scanner Manager");
    [RelayCommand] void NavigateSettings()       => Navigate(_settings,   "Settings");
    [RelayCommand] void NavigateReports()        => Navigate(_reports,    "Reports");
    [RelayCommand] void NavigateBackup()         => Navigate(_backup,     "Backup & Restore");
    [RelayCommand] void NavigateUsers()          => Navigate(_users,      "User Management");

    private void Navigate(BaseViewModel vm, string title) { CurrentPage = vm; CurrentPageTitle = title; }
}
