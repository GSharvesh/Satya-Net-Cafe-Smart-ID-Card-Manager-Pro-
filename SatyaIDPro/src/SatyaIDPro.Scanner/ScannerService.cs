using Microsoft.Extensions.Logging;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace SatyaIDPro.Scanner;

/// <summary>
/// Windows Image Acquisition (WIA) scanner service.
/// Uses the Windows built-in WIA 2.0 COM component — no third-party NuGet required.
/// Supports flatbed and ADF scanning with configurable DPI and colour mode.
/// </summary>
[SupportedOSPlatform("windows")]
public class ScannerService : IScannerService
{
    private readonly ILogger<ScannerService> _logger;

    public ScannerService(ILogger<ScannerService> logger) => _logger = logger;

    /// <summary>Returns the friendly name of every WIA scanner device installed.</summary>
    public Task<IEnumerable<string>> GetAvailableScannersAsync()
    {
        var names = new List<string>();
        try
        {
            // WIA.DeviceManager (ProgID: WIA.DeviceManager)
            var type = Type.GetTypeFromProgID("WIA.DeviceManager");
            if (type is null) return Task.FromResult<IEnumerable<string>>(names);
            dynamic manager = Activator.CreateInstance(type)!;
            dynamic deviceInfos = manager.DeviceInfos;
            for (int i = 1; i <= deviceInfos.Count; i++)
            {
                dynamic info = deviceInfos[i];
                // DeviceType 1 = Scanner
                if ((int)info.Type == 1)
                    names.Add((string)info.Properties["Name"].Value);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "WIA enumeration failed.");
        }
        return Task.FromResult<IEnumerable<string>>(names);
    }

    /// <summary>Scan a single page from the named device and return PNG bytes.</summary>
    public async Task<byte[]> ScanAsync(string scannerName, ScanOptions options, CancellationToken ct = default)
    {
        return await Task.Run(() =>
        {
            try
            {
                var type = Type.GetTypeFromProgID("WIA.DeviceManager");
                if (type is null) return Array.Empty<byte>();
                dynamic manager = Activator.CreateInstance(type)!;
                dynamic deviceInfos = manager.DeviceInfos;

                dynamic? targetDevice = null;
                for (int i = 1; i <= deviceInfos.Count; i++)
                {
                    dynamic info = deviceInfos[i];
                    if ((int)info.Type == 1 && (string)info.Properties["Name"].Value == scannerName)
                    {
                        targetDevice = info.Connect();
                        break;
                    }
                }

                if (targetDevice is null)
                {
                    _logger.LogWarning("Scanner '{Name}' not found.", scannerName);
                    return Array.Empty<byte>();
                }

                // Configure scanner item (first item = flatbed/ADF)
                dynamic item = targetDevice.Items[1];
                SetWiaProperty(item.Properties, "6146", options.ColorMode ? 1 : 0);      // Color mode
                SetWiaProperty(item.Properties, "6147", options.Dpi);                    // Horizontal DPI
                SetWiaProperty(item.Properties, "6148", options.Dpi);                    // Vertical DPI

                // Perform the scan
                var imageFile = item.Transfer("{B96B3CAB-0728-11D3-9D7B-0000F81EF32E}"); // PNG format GUID
                byte[] result = (byte[])imageFile.FileData.BinaryData;
                _logger.LogInformation("Scanned {Bytes} bytes from {Scanner}", result.Length, scannerName);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "WIA scan failed on '{Scanner}'", scannerName);
                return Array.Empty<byte>();
            }
        }, ct);
    }

    public async Task<bool> IsAvailableAsync(string scannerName, CancellationToken ct = default)
    {
        var list = await GetAvailableScannersAsync();
        return list.Contains(scannerName);
    }

    private static void SetWiaProperty(dynamic properties, string propId, int value)
    {
        try
        {
            foreach (dynamic prop in properties)
                if (prop.PropertyID.ToString() == propId)
                { prop.Value = value; return; }
        }
        catch { /* property not supported by this device, ignore */ }
    }
}
