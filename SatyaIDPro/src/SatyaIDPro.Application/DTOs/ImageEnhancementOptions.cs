namespace SatyaIDPro.Application.DTOs;

public class ImageEnhancementOptions
{
    public float Brightness { get; set; } = 0f;      // -1 to 1
    public float Contrast { get; set; } = 0f;        // -1 to 1
    public float Saturation { get; set; } = 0f;      // -1 to 1
    public float Exposure { get; set; } = 0f;
    public float Gamma { get; set; } = 1f;
    public float Temperature { get; set; } = 0f;
    public float Tint { get; set; } = 0f;
    public float Hue { get; set; } = 0f;
    public float Sharpness { get; set; } = 0f;
    public float Blur { get; set; } = 0f;
    public float NoiseReduction { get; set; } = 0f;
    public float ShadowRecovery { get; set; } = 0f;
    public float HighlightRecovery { get; set; } = 0f;
    public bool AutoEnhance { get; set; } = false;
    public bool AutoWhiteBalance { get; set; } = false;
}

public class CropRegion
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
}
