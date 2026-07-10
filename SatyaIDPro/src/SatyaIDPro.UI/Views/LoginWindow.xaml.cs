using SatyaIDPro.UI.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace SatyaIDPro.UI.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        // Focus username box on open
        Loaded += (_, _) => UsernameBox.Focus();
    }

    private void Header_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left) DragMove();
    }

    /// <summary>
    /// Manually injects the PasswordBox value into the ViewModel
    /// (WPF PasswordBox intentionally does not support two-way binding).
    /// </summary>
    private async void SignIn_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
        {
            vm.Password = PwdBox.Password;   // inject password
            await vm.LoginCommand.ExecuteAsync(null);
        }
    }

    /// <summary>Press Enter in username or password field to trigger login.</summary>
    private async void Field_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) await TryLoginAsync();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) _ = TryLoginAsync();
    }

    private async System.Threading.Tasks.Task TryLoginAsync()
    {
        if (DataContext is LoginViewModel vm)
        {
            vm.Password = PwdBox.Password;
            await vm.LoginCommand.ExecuteAsync(null);
        }
    }
}
