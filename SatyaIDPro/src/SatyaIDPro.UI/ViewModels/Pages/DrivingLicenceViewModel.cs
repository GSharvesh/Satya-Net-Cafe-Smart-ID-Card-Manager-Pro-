using CommunityToolkit.Mvvm.ComponentModel;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class DrivingLicenceViewModel : DocumentBaseViewModel
{
    public override DocumentType DocumentType => DocumentType.DrivingLicence;

    [ObservableProperty] private string _dlNumber = string.Empty;
    [ObservableProperty] private string _vehicleClass = string.Empty;
    [ObservableProperty] private string _validUpto = string.Empty;
    [ObservableProperty] private string _issuingAuthority = string.Empty;

    public DrivingLicenceViewModel(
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
        DlNumber = r.DlNumber ?? string.Empty;
    }
}
