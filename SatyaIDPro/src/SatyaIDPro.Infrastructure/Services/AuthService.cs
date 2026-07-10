using Microsoft.Extensions.Logging;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Interfaces;
using SatyaIDPro.Infrastructure.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace SatyaIDPro.Infrastructure.Services;

/// <summary>Handles login, logout, password hashing and activity logging.</summary>
public class AuthService : IAuthService
{
    private readonly UserRepository _users;
    private readonly IRepository<ActivityLog> _logs;
    private readonly ILogger<AuthService> _logger;

    public AppUser? CurrentUser { get; private set; }

    public AuthService(UserRepository users, IRepository<ActivityLog> logs, ILogger<AuthService> logger)
    {
        _users = users;
        _logs = logs;
        _logger = logger;
    }

    public async Task<AppUser?> LoginAsync(string username, string password, CancellationToken ct = default)
    {
        var user = await _users.GetByUsernameAsync(username, ct);
        if (user is null || !user.IsActive) return null;

        if (user.PasswordHash != HashPassword(password)) return null;

        user.LastLoginAt = DateTime.UtcNow;
        await _users.UpdateAsync(user, ct);
        CurrentUser = user;

        await LogActivityAsync(user.Id, "LOGIN", $"User '{username}' logged in.", ct);
        _logger.LogInformation("User {Username} logged in.", username);
        return user;
    }

    public async Task LogoutAsync(int userId, CancellationToken ct = default)
    {
        await LogActivityAsync(userId, "LOGOUT", null, ct);
        CurrentUser = null;
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct);
        if (user is null || user.PasswordHash != HashPassword(currentPassword)) return false;
        user.PasswordHash = HashPassword(newPassword);
        await _users.UpdateAsync(user, ct);
        await LogActivityAsync(userId, "PASSWORD_CHANGE", null, ct);
        return true;
    }

    public async Task LogActivityAsync(int userId, string action, string? details = null, CancellationToken ct = default)
    {
        await _logs.AddAsync(new ActivityLog
        {
            UserId = userId, Action = action, Details = details, Timestamp = DateTime.UtcNow
        }, ct);
    }

    public static string HashPassword(string password)
        => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password + "satya_salt")));
}
