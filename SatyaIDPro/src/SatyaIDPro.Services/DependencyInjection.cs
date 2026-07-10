using Microsoft.Extensions.DependencyInjection;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Services.OCR;
using SatyaIDPro.Services.QRCode;

namespace SatyaIDPro.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services, string tessDataPath)
    {
        services.AddScoped(sp =>
            new TesseractOcrService(tessDataPath,
                sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<TesseractOcrService>>()));
        services.AddScoped<QRCodeService>();
        services.AddScoped<PdfConversionService>();
        services.AddScoped<IDocumentDetectionService, DocumentDetectionService>();
        return services;
    }
}
