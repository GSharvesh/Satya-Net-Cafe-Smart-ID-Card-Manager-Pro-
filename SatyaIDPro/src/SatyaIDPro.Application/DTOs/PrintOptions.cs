using SatyaIDPro.Domain.Enums;

namespace SatyaIDPro.Application.DTOs;

public class PrintOptions
{
    public string PrinterName { get; set; } = string.Empty;
    public PrintLayout Layout { get; set; } = PrintLayout.Single;
    public PrintSide Side { get; set; } = PrintSide.Both;
    public CardSize CardSize { get; set; } = CardSize.CR80;
    public int Dpi { get; set; } = 300;
    public bool AutoCropMarks { get; set; } = true;
    public bool AutoBleed { get; set; } = false;
    public double MarginMm { get; set; } = 3.0;
    public bool CenterOnPage { get; set; } = true;
    public double ScalePercent { get; set; } = 100.0;
    public bool IsLandscape { get; set; } = false;
    public int Copies { get; set; } = 1;
    // Custom card size
    public double CustomWidthMm { get; set; } = 85.725;
    public double CustomHeightMm { get; set; } = 53.975;
}

public class ScanOptions
{
    public int Dpi { get; set; } = 300;
    public bool ColorMode { get; set; } = true;
    public bool AutoCrop { get; set; } = true;
    public bool AutoRotate { get; set; } = true;
    public bool Deskew { get; set; } = true;
    public bool ColorCorrection { get; set; } = true;
    public bool UseAdf { get; set; } = false;
}
