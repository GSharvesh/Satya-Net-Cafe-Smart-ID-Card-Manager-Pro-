using CommunityToolkit.Mvvm.ComponentModel;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class PanViewModel : DocumentBaseViewModel
{
    public override DocumentType DocumentType => DocumentType.PAN;

    [ObservableProperty] private string _panNumber = string.Empty;

    public PanViewModel(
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
        PanNumber = r.PanNumber ?? string.Empty;
    }
}
