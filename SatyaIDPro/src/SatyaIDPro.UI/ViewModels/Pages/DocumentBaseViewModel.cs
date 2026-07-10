using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Entities;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;
using System.Windows.Media.Imaging;

namespace SatyaIDPro.UI.ViewModels.Pages;

/// <summary>
/// Shared base for all document modules (Aadhaar, PAN, Voter ID…).
/// Handles: import, OCR extraction, photo editing, preview, print.
/// </summary>
public abstract partial class DocumentBaseViewModel : BaseViewModel
{
    protected readonly IDocumentDetectionService _detection;
    protected readonly IImageProcessingService _imaging;
    protected readonly IPrintService _printing;
    protected readonly PrintJobRepository _jobs;
    protected readonly CustomerRepository _customers;
    protected readonly IAuthService _auth;

    public abstract DocumentType DocumentType { get; }

    // ── Extracted data ─────────────────────────────────────────────────────────
    [ObservableProperty] private DocumentExtractResult? _extractResult;
    [ObservableProperty] private BitmapImage? _frontPreview;
    [ObservableProperty] private BitmapImage? _backPreview;
    [ObservableProperty] private BitmapImage? _photoPreview;
    [ObservableProperty] private BitmapImage? _cardPreview;

    // ── Editable fields ────────────────────────────────────────────────────────
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _fatherName = string.Empty;
    [ObservableProperty] private string _dateOfBirth = string.Empty;
    [ObservableProperty] private string _gender = string.Empty;
    [ObservableProperty] private string _address = string.Empty;
    [ObservableProperty] private string _documentNumber = string.Empty;

    // ── Photo editor ───────────────────────────────────────────────────────────
    [ObservableProperty] private float _brightness;
    [ObservableProperty] private float _contrast;
    [ObservableProperty] private float _saturation;
    [ObservableProperty] private float _sharpness;
    [ObservableProperty] private float _blur;
    [ObservableProperty] private bool _autoEnhance;

    // ── Print options ─────────────────────────────────────────────────────────
    [ObservableProperty] private PrintOptions _printOptions = new();
    [ObservableProperty] private IEnumerable<string> _availablePrinters = Enumerable.Empty<string>();
    [ObservableProperty] private int _copies = 1;

    // ── Customer link ─────────────────────────────────────────────────────────
    [ObservableProperty] private string _customerName = string.Empty;
    [ObservableProperty] private string _customerPhone = string.Empty;

    // ── State flags ────────────────────────────────────────────────────────────
    [ObservableProperty] private bool _isDocumentLoaded;
    [ObservableProperty] private bool _hasPhoto;

    protected DocumentBaseViewModel(
        IDocumentDetectionService detection,
        IImageProcessingService imaging,
        IPrintService printing,
        PrintJobRepository jobs,
        CustomerRepository customers,
        IAuthService auth)
    {
        _detection = detection;
        _imaging = imaging;
        _printing = printing;
        _jobs = jobs;
        _customers = customers;
        _auth = auth;
    }

    // ── Import ─────────────────────────────────────────────────────────────────

    [RelayCommand]
    public async Task ImportFileAsync()
    {
        var dlg = new OpenFileDialog
        {
            Title = "Import Document",
            Filter = "All Supported|*.pdf;*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.webp|PDF|*.pdf|Images|*.jpg;*.jpeg;*.png;*.bmp;*.tiff",
            Multiselect = false
        };
        if (dlg.ShowDialog() != true) return;
        await LoadDocumentAsync(dlg.FileName);
    }

    [RelayCommand]
    public async Task DropFileAsync(string filePath)
        => await LoadDocumentAsync(filePath);

    private async Task LoadDocumentAsync(string filePath)
    {
        SetBusy(true, "Detecting document fields…");
        try
        {
            var result = await _detection.ExtractAsync(filePath, DocumentType);
            if (!result.IsSuccess)
            {
                SetError(result.ErrorMessage ?? "Detection failed.");
                return;
            }
            ExtractResult = result;
            PopulateFields(result);
            UpdatePreviews(result);
            IsDocumentLoaded = true;
            await RefreshCardPreviewAsync();
            StatusMessage = "Document loaded successfully.";
        }
        catch (Exception ex) { SetError(ex.Message); }
        finally { SetBusy(false); }
    }

    protected virtual void PopulateFields(DocumentExtractResult r)
    {
        Name          = r.Name ?? string.Empty;
        FatherName    = r.FatherName ?? string.Empty;
        DateOfBirth   = r.DateOfBirth ?? string.Empty;
        Gender        = r.Gender ?? string.Empty;
        Address       = r.Address ?? string.Empty;
        DocumentNumber = r.AadhaarUID ?? r.PanNumber ?? r.EpicNumber ?? r.DlNumber ?? r.PassportNumber ?? string.Empty;
    }

    private void UpdatePreviews(DocumentExtractResult r)
    {
        if (r.FrontImage is not null) FrontPreview = ToBitmapImage(r.FrontImage);
        if (r.BackImage is not null)  BackPreview  = ToBitmapImage(r.BackImage);
        if (r.Photo is not null)      { PhotoPreview = ToBitmapImage(r.Photo); HasPhoto = true; }
    }

    // ── Photo editing ──────────────────────────────────────────────────────────

    [RelayCommand]
    public async Task ApplyPhotoEnhancementsAsync()
    {
        if (ExtractResult?.Photo is null) return;
        SetBusy(true, "Enhancing photo…");
        try
        {
            var opts = new ImageEnhancementOptions
            {
                Brightness = Brightness,
                Contrast   = Contrast,
                Saturation = Saturation,
                Sharpness  = Sharpness,
                Blur       = Blur,
                AutoEnhance = AutoEnhance
            };
            var enhanced = await _imaging.EnhanceAsync(ExtractResult.Photo, opts);
            ExtractResult.Photo = enhanced;
            PhotoPreview = ToBitmapImage(enhanced);
            await RefreshCardPreviewAsync();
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
        PhotoPreview = ToBitmapImage(result);
        SetBusy(false);
    }

    [RelayCommand]
    public void ResetPhotoAdjustments()
    {
        Brightness = 0; Contrast = 0; Saturation = 0; Sharpness = 0; Blur = 0; AutoEnhance = false;
    }

    // ── Card preview ───────────────────────────────────────────────────────────

    [RelayCommand]
    public async Task RefreshCardPreviewAsync()
    {
        if (ExtractResult is null) return;
        try
        {
            var job = BuildPrintJob();
            var previewBytes = await _printing.RenderPreviewAsync(job, PrintOptions);
            if (previewBytes.Length > 0)
                CardPreview = ToBitmapImage(previewBytes);
        }
        catch { /* preview failure is non-fatal */ }
    }

    // ── Print ──────────────────────────────────────────────────────────────────

    [RelayCommand]
    public async Task PrintAsync()
    {
        if (ExtractResult is null) { SetError("No document loaded."); return; }
        SetBusy(true, "Printing…");
        try
        {
            var job = await SaveJobAsync();
            PrintOptions.Copies = Copies;
            var ok = await _printing.PrintJobAsync(job, PrintOptions);
            if (ok)
            {
                job.Status = JobStatus.Completed;
                job.PrintedAt = DateTime.UtcNow;
                job.PrintCount++;
                await _jobs.UpdateAsync(job);
                StatusMessage = "Printed successfully!";
            }
            else SetError("Print failed. Check printer.");
        }
        catch (Exception ex) { SetError(ex.Message); }
        finally { SetBusy(false); }
    }

    [RelayCommand]
    public async Task LoadPrintersAsync()
    {
        AvailablePrinters = await _printing.GetAvailablePrintersAsync();
    }

    // ── Save ───────────────────────────────────────────────────────────────────

    [RelayCommand]
    public async Task SaveAsync()
    {
        if (ExtractResult is null) return;
        SetBusy(true, "Saving…");
        await SaveJobAsync();
        SetBusy(false);
        StatusMessage = "Saved to history.";
    }

    private async Task<PrintJob> SaveJobAsync()
    {
        // Upsert customer
        Customer? customer = null;
        if (!string.IsNullOrWhiteSpace(CustomerPhone))
        {
            var existing = (await _customers.FindAsync(c => c.Phone == CustomerPhone)).FirstOrDefault();
            if (existing is not null)
            {
                existing.Name = CustomerName.Length > 0 ? CustomerName : existing.Name;
                existing.UpdatedAt = DateTime.UtcNow;
                await _customers.UpdateAsync(existing);
                customer = existing;
            }
            else
            {
                customer = await _customers.AddAsync(new Customer
                {
                    Name = CustomerName,
                    Phone = CustomerPhone,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
        }

        var job = BuildPrintJob();
        job.CustomerId = customer?.Id;
        job.OperatorName = _auth.CurrentUser?.Username;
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

    // ── Utility ────────────────────────────────────────────────────────────────

    protected static BitmapImage ToBitmapImage(byte[] bytes)
    {
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.StreamSource = new MemoryStream(bytes);
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.EndInit();
        bmp.Freeze();
        return bmp;
    }
}
