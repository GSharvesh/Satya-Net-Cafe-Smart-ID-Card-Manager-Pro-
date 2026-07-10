using System.Drawing;
using System.Drawing.Imaging;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using ZXing.QrCode.Internal;
using ZXing.Windows.Compatibility;

namespace SatyaIDPro.Services.QRCode;

/// <summary>Reads and generates QR codes / barcodes using ZXing.NET Windows Compatibility.</summary>
public class QRCodeService
{
    /// <summary>Decode a QR or barcode from image bytes. Returns null if not found.</summary>
    public string? Decode(byte[] imageBytes)
    {
        if (imageBytes is null || imageBytes.Length == 0) return null;
        try
        {
            using var ms = new MemoryStream(imageBytes);
            using var bitmap = new Bitmap(ms);

            // BarcodeReader (non-generic) from ZXing.Windows.Compatibility works with Bitmap directly
            var reader = new BarcodeReader
            {
                AutoRotate = true,
                Options = new DecodingOptions
                {
                    TryHarder = true
                }
            };
            var result = reader.Decode(bitmap);
            return result?.Text;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Generate a QR code PNG image from text data.</summary>
    public byte[] Generate(string data, int size = 200)
    {
        var writer = new BarcodeWriter
        {
            Format = BarcodeFormat.QR_CODE,
            Options = new QrCodeEncodingOptions
            {
                Width = size,
                Height = size,
                Margin = 1,
                ErrorCorrection = ErrorCorrectionLevel.M
            }
        };

        using var bitmap = writer.Write(data);
        using var ms = new MemoryStream();
        bitmap.Save(ms, ImageFormat.Png);
        return ms.ToArray();
    }
}
