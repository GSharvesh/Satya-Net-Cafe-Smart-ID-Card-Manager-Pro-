using SatyaIDPro.Application.DTOs;

namespace SatyaIDPro.Application.Interfaces;

/// <summary>Photo editing and image enhancement operations.</summary>
public interface IImageProcessingService
{
    Task<byte[]> EnhanceAsync(byte[] imageData, ImageEnhancementOptions options, CancellationToken ct = default);
    Task<byte[]> RemoveBackgroundAsync(byte[] imageData, CancellationToken ct = default);
    Task<byte[]> CropAsync(byte[] imageData, CropRegion region, CancellationToken ct = default);
    Task<byte[]> ResizeAsync(byte[] imageData, int width, int height, CancellationToken ct = default);
    Task<byte[]> AutoWhiteBalanceAsync(byte[] imageData, CancellationToken ct = default);
    Task<byte[]> RotateAsync(byte[] imageData, float degrees, CancellationToken ct = default);
    Task<byte[]> FlipAsync(byte[] imageData, bool horizontal, bool vertical, CancellationToken ct = default);
}
