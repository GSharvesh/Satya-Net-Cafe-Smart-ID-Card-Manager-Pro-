using Microsoft.Extensions.Logging;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Enums;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.Versioning;

namespace SatyaIDPro.Printing;

/// <summary>
/// Windows print service using System.Drawing.Printing.
/// Renders CR80 PVC cards in configurable layouts (1-up to 16-up)
/// onto any installed printer at 300 DPI.
/// </summary>
[SupportedOSPlatform("windows")]
public class PrintService : IPrintService
{
    private readonly ILogger<PrintService> _logger;

    // CR80 card dimensions in inches
    private const double CardWidthIn = 3.375;
    private const double CardHeightIn = 2.125;

    public PrintService(ILogger<PrintService> logger) => _logger = logger;

    public Task<IEnumerable<string>> GetAvailablePrintersAsync()
    {
        var printers = PrinterSettings.InstalledPrinters
            .Cast<string>()
            .OrderBy(p => p);
        return Task.FromResult<IEnumerable<string>>(printers);
    }

    public async Task<bool> PrintJobAsync(PrintJob job, PrintOptions options, CancellationToken ct = default)
    {
        try
        {
            var images = await CollectImagesAsync(job, options);
            if (images.Count == 0) return false;

            await Task.Run(() => SendToPrinter(images, options, job), ct);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Print failed for job {JobId}", job.Id);
            return false;
        }
    }

    public async Task<byte[]> RenderPreviewAsync(PrintJob job, PrintOptions options, CancellationToken ct = default)
    {
        var images = await CollectImagesAsync(job, options);
        if (images.Count == 0) return Array.Empty<byte>();

        return await Task.Run(() =>
        {
            int dpi = options.Dpi;
            double pageWidthIn = options.IsLandscape ? 11.0 : 8.5;
            double pageHeightIn = options.IsLandscape ? 8.5 : 11.0;
            int pageW = (int)(pageWidthIn * dpi);
            int pageH = (int)(pageHeightIn * dpi);

            using var page = new Bitmap(pageW, pageH);
            using var g = Graphics.FromImage(page);
            g.Clear(Color.White);
            DrawCards(g, images, options, dpi, pageW, pageH);

            using var ms = new MemoryStream();
            page.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return ms.ToArray();
        }, ct);
    }

    public async Task<bool> TestPrintAsync(string printerName, CancellationToken ct = default)
    {
        try
        {
            await Task.Run(() =>
            {
                var pd = new PrintDocument { PrinterSettings = { PrinterName = printerName } };
                pd.PrintPage += (s, e) =>
                {
                    e.Graphics!.DrawString(
                        $"SATYA ID PRO – Test Page\n{DateTime.Now:dd MMM yyyy HH:mm}",
                        new Font("Segoe UI", 18),
                        Brushes.Black,
                        new PointF(100, 100));
                    e.HasMorePages = false;
                };
                pd.Print();
            }, ct);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Test print failed on {Printer}", printerName);
            return false;
        }
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private static async Task<List<Bitmap>> CollectImagesAsync(PrintJob job, PrintOptions options)
    {
        var list = new List<Bitmap>();

        async Task AddPath(string? path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            var bytes = await File.ReadAllBytesAsync(path);
            using var ms = new MemoryStream(bytes);
            list.Add(new Bitmap(ms));
        }

        if (options.Side != PrintSide.BackOnly)
            await AddPath(job.FrontImagePath);
        if (options.Side != PrintSide.FrontOnly)
            await AddPath(job.BackImagePath);

        return list;
    }

    private void SendToPrinter(List<Bitmap> images, PrintOptions options, PrintJob job)
    {
        var pd = new PrintDocument
        {
            DocumentName = $"SatyaIDPro_{job.Id}",
            PrinterSettings = { PrinterName = options.PrinterName, Copies = (short)options.Copies }
        };
        pd.DefaultPageSettings.Landscape = options.IsLandscape;
        pd.PrintPage += (s, e) =>
        {
            DrawCards(e.Graphics!, images, options, options.Dpi,
                e.PageBounds.Width, e.PageBounds.Height);
            e.HasMorePages = false;
        };
        pd.Print();
        _logger.LogInformation("Printed job {JobId} on {Printer}", job.Id, options.PrinterName);
    }

    private static void DrawCards(Graphics g, List<Bitmap> images, PrintOptions options, int dpi, int pageW, int pageH)
    {
        if (images.Count == 0) return;

        double marginPx = options.MarginMm / 25.4 * dpi;
        double cardW = CardWidthIn * dpi * options.ScalePercent / 100.0;
        double cardH = CardHeightIn * dpi * options.ScalePercent / 100.0;

        int cols = options.Layout switch
        {
            PrintLayout.Two or PrintLayout.Four or PrintLayout.Eight or PrintLayout.Sixteen => 2,
            PrintLayout.Three or PrintLayout.Six or PrintLayout.Twelve => 3,
            PrintLayout.Five or PrintLayout.Ten => 2,
            _ => 1
        };
        int rows = (int)options.Layout / cols;
        rows = Math.Max(1, rows);

        double totalW = cols * cardW + (cols + 1) * marginPx;
        double totalH = rows * cardH + (rows + 1) * marginPx;
        double offsetX = options.CenterOnPage ? (pageW - totalW) / 2 : marginPx;
        double offsetY = options.CenterOnPage ? (pageH - totalH) / 2 : marginPx;

        int imgIdx = 0;
        for (int r = 0; r < rows && imgIdx < images.Count; r++)
        {
            for (int c = 0; c < cols && imgIdx < images.Count; c++)
            {
                var x = (float)(offsetX + marginPx + c * (cardW + marginPx));
                var y = (float)(offsetY + marginPx + r * (cardH + marginPx));
                var rect = new RectangleF(x, y, (float)cardW, (float)cardH);
                g.DrawImage(images[imgIdx], rect);

                if (options.AutoCropMarks)
                    DrawCropMarks(g, rect, 10f);

                imgIdx++;
            }
        }
    }

    private static void DrawCropMarks(Graphics g, RectangleF card, float size)
    {
        var pen = new Pen(Color.Black, 0.5f);
        float x1 = card.Left, y1 = card.Top, x2 = card.Right, y2 = card.Bottom;
        // Corners: TL, TR, BL, BR
        g.DrawLine(pen, x1 - size, y1, x1, y1);
        g.DrawLine(pen, x1, y1 - size, x1, y1);
        g.DrawLine(pen, x2, y1, x2 + size, y1);
        g.DrawLine(pen, x2, y1 - size, x2, y1);
        g.DrawLine(pen, x1 - size, y2, x1, y2);
        g.DrawLine(pen, x1, y2, x1, y2 + size);
        g.DrawLine(pen, x2, y2, x2 + size, y2);
        g.DrawLine(pen, x2, y2, x2, y2 + size);
    }
}
