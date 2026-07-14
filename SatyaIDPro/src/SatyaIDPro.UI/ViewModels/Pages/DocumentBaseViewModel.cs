using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;
using System.IO;
using System.Windows.Media.Imaging;

namespace SatyaIDPro.UI.ViewModels.Pages;

/// <summary>
/// Shared base ViewModel for every document type (Aadhaar, PAN, Voter, DL…).
/// Import → preview → edit → print.
/// OCR is optional — the image preview always works.
/// </summary>
public abstract partial class DocumentBaseViewModel : BaseViewModel
{
    protected readonly IDocumentDetectionService _detection;
    protected readonly IImageProcessingService   _imaging;
    protected readonly IPrintService             _printing;
    protected readonly PrintJobRepository        _jobs;
    protected readonly CustomerRepository        _customers;
    protected readonly IAuthService              _auth;

    public abstract DocumentType DocumentType { get; }

    // ── Previews ───────────────────────────────────────────────────────────────
    [ObservableProperty] private BitmapImage? _frontPreview;
    [ObservableProperty] private BitmapImage? _backPreview;
    [ObservableProperty] private BitmapImage? _photoPreview;
    [ObservableProperty] private BitmapImage? _cardPreview;
    [ObservableProperty] private DocumentExtractResult? _extractResult;

    // ── Editable fields ────────────────────────────────────────────────────────
    [ObservableProperty] private string _name          = string.Empty;
    [ObservableProperty] private string _fatherName    = string.Empty;
    [ObservableProperty] private string _dateOfBirth   = string.Empty;
    [ObservableProperty] private string _gender        = string.Empty;
    [ObservableProperty] private string _address       = string.Empty;
    [ObservableProperty] private string _documentNumber= string.Empty;

    // ── Photo adjustments ─────────────────────────────────────────────────────
    [ObservableProperty] private float _brightness;
    [ObservableProperty] private float _contrast;
    [ObservableProperty] private float _saturation;
    [ObservableProperty] private float _sharpness;
    [ObservableProperty] private float _blur;
    [ObservableProperty] private bool  _autoEnhance;

    // ── Print ─────────────────────────────────────────────────────────────────
    [ObservableProperty] private PrintOptions _printOptions = new();
    [ObservableProperty] private IEnumerable<string> _availablePrinters = Enumerable.Empty<string>();
    [ObservableProperty] private int _copies = 1;

    // ── Customer ──────────────────────────────────────────────────────────────
    [ObservableProperty] private string _customerName  = string.Empty;
    [ObservableProperty] private string _customerPhone = string.Empty;

    // ── State ─────────────────────────────────────────────────────────────────
    [ObservableProperty] private bool   _isDocumentLoaded;
    [ObservableProperty] private bool   _hasPhoto;
    [ObservableProperty] private string _loadedFileName = string.Empty;

    protected DocumentBaseViewModel(
        IDocumentDetectionService detection,
        IImageProcessingService   imaging,
        IPrintService             printing,
        PrintJobRepository        jobs,
        CustomerRepository        customers,
        IAuthService              auth)
    {
        _detection = detection;
        _imaging   = imaging;
        _printing  = printing;
        _jobs      = jobs;
        _customers = customers;
        _auth      = auth;
    }

    // ── Import File ────────────────────────────────────────────────────────────

    [RelayCommand]
    public async Task ImportFileAsync()
    {
        var dlg = new OpenFileDialog
        {
            Title  = "Import Document – Select PDF or Image",
            Filter = "All Supported|*.pdf;*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.webp" +
                     "|PDF Files|*.pdf" +
                     "|Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.webp",
            Multiselect = false
        };
        if (dlg.ShowDialog() != true) return;
        await LoadDocumentAsync(dlg.FileName);
    }

    [RelayCommand]
    public async Task DropFileAsync(string filePath)
        => await LoadDocumentAsync(filePath);

    // ── Core load method ───────────────────────────────────────────────────────

    private async Task LoadDocumentAsync(string filePath)
    {
        HasError = false;
        SetBusy(true, $"Loading {Path.GetFileName(filePath)}…");

        try
        {
            LoadedFileName = Path.GetFileName(filePath);

            var result = await _detection.ExtractAsync(filePath, DocumentType);
            ExtractResult = result;

            // ── Show front image immediately ──────────────────────────────
            if (result.FrontImage?.Length > 0)
            {
                FrontPreview = BytesToBitmap(result.FrontImage);
                CardPreview  = FrontPreview;   // default card preview = front image
                IsDocumentLoaded = true;
            }
            else
            {
                // Even if PDF conversion failed, try showing raw file as image
                try
                {
                    var raw = await File.ReadAllBytesAsync(filePath);
                    FrontPreview     = BytesToBitmap(raw);
                    CardPreview      = FrontPreview;
                    IsDocumentLoaded = true;
                }
                catch { /* not an image */ }
            }

            if (result.BackImage?.Length > 0)
                BackPreview = BytesToBitmap(result.BackImage);

            if (result.Photo?.Length > 0)
            {
                PhotoPreview = BytesToBitmap(result.Photo);
                HasPhoto     = true;
            }

            // ── Populate text fields ──────────────────────────────────────
            PopulateFields(result);

            // ── Load available printers in background ─────────────────────
            _ = LoadPrintersAsync();

            StatusMessage = IsDocumentLoaded
                ? $"✅ Loaded: {LoadedFileName}"
                : "⚠ Could not render preview — file may be unsupported.";

            if (!string.IsNullOrEmpty(result.ErrorMessage))
                StatusMessage += $"  (Note: {result.ErrorMessage})";
        }
        catch (Exception ex)
        {
            SetError($"Import failed: {ex.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    protected virtual void PopulateFields(DocumentExtractResult r)
    {
        Name           = r.Name           ?? string.Empty;
        FatherName     = r.FatherName     ?? string.Empty;
        DateOfBirth    = r.DateOfBirth    ?? string.Empty;
        Gender         = r.Gender         ?? string.Empty;
        Address        = r.Address        ?? string.Empty;
        DocumentNumber = r.AadhaarUID ?? r.PanNumber ?? r.EpicNumber
                      ?? r.DlNumber  ?? r.PassportNumber ?? string.Empty;
        if (!string.IsNullOrEmpty(Name) && string.IsNullOrEmpty(CustomerName))
            CustomerName = Name;
    }

    // ── Photo editor ───────────────────────────────────────────────────────────

    [RelayCommand]
    public async Task ApplyPhotoEnhancementsAsync()
    {
        if (ExtractResult?.Photo is null && PhotoPreview is null) return;
        SetBusy(true, "Enhancing photo…");
        try
        {
            var src = ExtractResult?.Photo ?? BitmapToBytes(PhotoPreview!);
            var opts = new ImageEnhancementOptions
            {
                Brightness  = Brightness,
                Contrast    = Contrast,
                Saturation  = Saturation,
                Sharpness   = Sharpness,
                Blur        = Blur,
                AutoEnhance = AutoEnhance
            };
            var enhanced = await _imaging.EnhanceAsync(src, opts);
            if (ExtractResult is not null) ExtractResult.Photo = enhanced;
            PhotoPreview = BytesToBitmap(enhanced);
        }
        catch (Exception ex) { SetError(ex.Message); }
        finally { SetBusy(false); }
    }

    [RelayCommand]
    public async Task RemoveBackgroundAsync()
    {
        if (ExtractResult?.Photo is null) return;
        SetBusy(true, "Removing background…");
        var result = await _imaging.RemoveBackgroundAsync(ExtractResult.Photo);
        ExtractResult.Photo = result;
        PhotoPreview = BytesToBitmap(result);
        SetBusy(false);
        StatusMessage = "Background removed.";
    }

    [RelayCommand]
    public void ResetPhotoAdjustments()
    {
        Brightness = 0; Contrast = 0; Saturation = 0;
        Sharpness  = 0; Blur     = 0; AutoEnhance = false;
    }

    // ── Card preview ───────────────────────────────────────────────────────────

    [RelayCommand]
    public async Task RefreshCardPreviewAsync()
    {
        if (!IsDocumentLoaded) return;
        try
        {
            var job = BuildPrintJob();
            if (job.FrontImagePath is null && ExtractResult?.FrontImage is null) return;

            // If we have no FrontImagePath but have raw bytes, use the FrontPreview directly
            if (FrontPreview is not null && job.FrontImagePath is null)
            {
                CardPreview = FrontPreview;
                return;
            }
            var preview = await _printing.RenderPreviewAsync(job, PrintOptions);
            if (preview.Length > 0) CardPreview = BytesToBitmap(preview);
        }
        catch { /* preview errors are non-fatal */ }
    }

    // ── Print ──────────────────────────────────────────────────────────────────

    [RelayCommand]
    public async Task PrintAsync()
    {
        if (!IsDocumentLoaded) { SetError("No document loaded. Please import a file first."); return; }
        if (string.IsNullOrWhiteSpace(PrintOptions.PrinterName))
        {
            var printers = (await _printing.GetAvailablePrintersAsync()).ToList();
            if (!printers.Any()) { SetError("No printer found. Connect a printer and try again."); return; }
            PrintOptions.PrinterName = printers[0];
        }

        SetBusy(true, "Sending to printer…");
        try
        {
            var job = await SaveJobAsync();
            PrintOptions.Copies = Copies;
            var ok = await _printing.PrintJobAsync(job, PrintOptions);
            if (ok)
            {
                job.Status    = JobStatus.Completed;
                job.PrintedAt = DateTime.UtcNow;
                job.PrintCount++;
                await _jobs.UpdateAsync(job);
                StatusMessage = $"✅ Printed {Copies} copy(s) successfully!";
            }
            else SetError("Print failed. Check printer connection.");
        }
        catch (Exception ex) { SetError($"Print error: {ex.Message}"); }
        finally { SetBusy(false); }
    }

    [RelayCommand]
    public async Task LoadPrintersAsync()
    {
        try { AvailablePrinters = await _printing.GetAvailablePrintersAsync(); }
        catch { /* silently ignore */ }
    }

    // ── Save ───────────────────────────────────────────────────────────────────

    [RelayCommand]
    public async Task SaveAsync()
    {
        if (!IsDocumentLoaded) return;
        SetBusy(true, "Saving record…");
        await SaveJobAsync();
        SetBusy(false);
        StatusMessage = "✅ Saved to history.";
    }

    private async Task<PrintJob> SaveJobAsync()
    {
        Customer? customer = null;
        if (!string.IsNullOrWhiteSpace(CustomerPhone))
        {
            var existing = (await _customers.FindAsync(c => c.Phone == CustomerPhone)).FirstOrDefault();
            if (existing is not null)
            {
                if (CustomerName.Length > 0) existing.Name = CustomerName;
                existing.UpdatedAt = DateTime.UtcNow;
                await _customers.UpdateAsync(existing);
                customer = existing;
            }
            else
            {
                customer = await _customers.AddAsync(new Customer
                {
                    Name      = CustomerName,
                    Phone     = CustomerPhone,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
        }
        var job = BuildPrintJob();
        job.CustomerId   = customer?.Id;
        job.OperatorName = _auth.CurrentUser?.Username ?? "Operator";
        return await _jobs.AddAsync(job);
    }

    protected virtual PrintJob BuildPrintJob() => new()
    {
        DocumentType   = DocumentType,
        DocumentNumber = DocumentNumber,
        Status         = JobStatus.Pending,
        Layout         = PrintOptions.Layout,
        Side           = PrintOptions.Side,
        CreatedAt      = DateTime.UtcNow
    };

    // ── Utilities ─────────────────────────────────────────────────────────────

    protected static BitmapImage BytesToBitmap(byte[] bytes)
    {
        if (bytes is null || bytes.Length == 0)
            return new BitmapImage();
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.CacheOption  = BitmapCacheOption.OnLoad;
        bmp.StreamSource = new MemoryStream(bytes);
        bmp.EndInit();
        bmp.Freeze();
        return bmp;
    }

    private static byte[] BitmapToBytes(BitmapImage bmp)
    {
        var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bmp));
        using var ms = new MemoryStream();
        encoder.Save(ms);
        return ms.ToArray();
    }
}
