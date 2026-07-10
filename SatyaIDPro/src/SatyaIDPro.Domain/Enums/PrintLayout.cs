namespace SatyaIDPro.Domain.Enums;

/// <summary>Number of cards per sheet layout.</summary>
public enum PrintLayout
{
    Single = 1,
    Two = 2,
    Three = 3,
    Four = 4,
    Five = 5,
    Six = 6,
    Eight = 8,
    Ten = 10,
    Twelve = 12,
    Sixteen = 16
}

public enum PrintSide
{
    FrontOnly,
    BackOnly,
    Both,
    Duplex,
    MirrorBack
}

public enum CardSize
{
    CR80,      // 85.6 × 54 mm  – standard PVC
    CR79,
    A4,
    Custom
}
