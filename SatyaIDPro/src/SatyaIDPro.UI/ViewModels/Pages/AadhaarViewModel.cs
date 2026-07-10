using CommunityToolkit.Mvvm.ComponentModel;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class AadhaarViewModel : DocumentBaseViewModel
{
    public override DocumentType DocumentType => DocumentType.Aadhaar;

    [ObservableProperty] private string _uid = string.Empty;
    [ObservableProperty] private string _vid = string.Empty;
    [ObservableProperty] private string _nameInHindi = string.Empty;
    [ObservableProperty] private string _qrData = string.Empty;

    public AadhaarViewModel(
        IDocumentDetectionService detection,
        IImageProcessingService imaging,
        IPrintService printing,
        PrintJobRepository jobs,
        CustomerRepository customers,
        IAuthService auth)
        : base(detection, imaging, printing, jobs, customers, auth) { }

    protected override void PopulateFields(DocumentExtractResult r)
    {
        base.PopulateFields(r);
        Uid         = r.AadhaarUID ?? string.Empty;
        Vid         = r.AadhaarVID ?? string.Empty;
        NameInHindi = r.NameInRegionalLanguage ?? string.Empty;
        QrData      = r.QrCodeData ?? string.Empty;
    }
}
