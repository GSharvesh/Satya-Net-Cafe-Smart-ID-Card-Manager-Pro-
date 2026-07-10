using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;
using System.Collections.ObjectModel;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class UserManagementViewModel : BaseViewModel
{
    private readonly UserRepository _users;
    private readonly IAuthService _auth;

    [ObservableProperty] private ObservableCollection<AppUser> _userList = new();
    [ObservableProperty] private AppUser? _selectedUser;
    [ObservableProperty] private string _newUsername = string.Empty;
    [ObservableProperty] private string _newPassword = string.Empty;
    [ObservableProperty] private UserRole _newRole = UserRole.Operator;
    [ObservableProperty] private string _currentPassword = string.Empty;
    [ObservableProperty] private string _changeNewPassword = string.Empty;

    public UserManagementViewModel(UserRepository users, IAuthService auth)
    {
        _users = users;
        _auth = auth;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        var all = await _users.GetAllAsync();
        UserList = new ObservableCollection<AppUser>(all);
    }

    [RelayCommand]
    public async Task AddUserAsync()
    {
        if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewPassword))
        { SetError("Username and password required."); return; }

        var existing = await _users.GetByUsernameAsync(NewUsername);
        if (existing is not null) { SetError("Username already exists."); return; }

        var hash = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(NewPassword + "satya_salt")));

        var user = new AppUser { Username = NewUsername, PasswordHash = hash, Role = NewRole };
        await _users.AddAsync(user);
        UserList.Add(user);
        NewUsername = string.Empty; NewPassword = string.Empty;
        StatusMessage = "User added.";
    }

    [RelayCommand]
    public async Task DeleteSelectedAsync()
    {
        if (SelectedUser is null) return;
        if (SelectedUser.Username == "admin") { SetError("Cannot delete the admin user."); return; }
        await _users.DeleteAsync(SelectedUser.Id);
        UserList.Remove(SelectedUser);
        SelectedUser = null;
    }

    [RelayCommand]
    public async Task ChangePasswordAsync()
    {
        if (_auth.CurrentUser is null) return;
        var ok = await _auth.ChangePasswordAsync(_auth.CurrentUser.Id, CurrentPassword, ChangeNewPassword);
        StatusMessage = ok ? "Password changed." : "Incorrect current password.";
        if (!ok) SetError("Incorrect current password.");
    }
}
