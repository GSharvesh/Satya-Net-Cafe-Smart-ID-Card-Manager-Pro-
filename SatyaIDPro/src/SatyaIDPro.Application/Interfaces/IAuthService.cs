using SatyaIDPro.Domain.Entities;

namespace SatyaIDPro.Application.Interfaces;

public interface IAuthService
{
    Task<AppUser?> LoginAsync(string username, string password, CancellationToken ct = default);
    Task LogoutAsync(int userId, CancellationToken ct = default);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword, CancellationToken ct = default);
    Task LogActivityAsync(int userId, string action, string? details = null, CancellationToken ct = default);
    AppUser? CurrentUser { get; }
}
