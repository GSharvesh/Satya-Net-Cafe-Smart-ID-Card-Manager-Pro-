using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SatyaIDPro.Infrastructure.Services;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Domain.Interfaces;
using SatyaIDPro.Infrastructure.Repositories;
using Xunit;

namespace SatyaIDPro.Tests.Unit;

public class AuthServiceTests
{
    [Fact]
    public async Task Login_ValidCredentials_ReturnsUser()
    {
        var hash = AuthService.HashPassword("admin123");

        var mockUsers = new Mock<UserRepository>(null!);
        mockUsers.Setup(x => x.GetByUsernameAsync("admin", default))
                 .ReturnsAsync(new AppUser
                 {
                     Id = 1, Username = "admin",
                     PasswordHash = hash,
                     Role = UserRole.Admin,
                     IsActive = true
                 });
        mockUsers.Setup(x => x.UpdateAsync(It.IsAny<AppUser>(), default))
                 .Returns(Task.CompletedTask);

        var mockLogs = new Mock<IRepository<ActivityLog>>();
        mockLogs.Setup(x => x.AddAsync(It.IsAny<ActivityLog>(), default))
                .ReturnsAsync(new ActivityLog());

        var svc = new AuthService(mockUsers.Object, mockLogs.Object, NullLogger<AuthService>.Instance);

        var result = await svc.LoginAsync("admin", "admin123");

        result.Should().NotBeNull();
        result!.Username.Should().Be("admin");
        svc.CurrentUser.Should().NotBeNull();
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNull()
    {
        var hash = AuthService.HashPassword("correct");

        var mockUsers = new Mock<UserRepository>(null!);
        mockUsers.Setup(x => x.GetByUsernameAsync("admin", default))
                 .ReturnsAsync(new AppUser { Username = "admin", PasswordHash = hash, IsActive = true });

        var mockLogs = new Mock<IRepository<ActivityLog>>();
        var svc = new AuthService(mockUsers.Object, mockLogs.Object, NullLogger<AuthService>.Instance);

        var result = await svc.LoginAsync("admin", "wrong");

        result.Should().BeNull();
    }
}
