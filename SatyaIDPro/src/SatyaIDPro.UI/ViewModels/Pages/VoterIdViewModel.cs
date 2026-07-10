using CommunityToolkit.Mvvm.ComponentModel;
using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class VoterIdViewModel : DocumentBaseViewModel
{
    public override DocumentType DocumentType => DocumentType.VoterID;

    [ObservableProperty] private string _epicNumber = string.Empty;
    [ObservableProperty] private string _part = string.Empty;
    [ObservableProperty] private string _serialNo = string.Empty;

    public VoterIdViewModel(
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
        EpicNumber = r.EpicNumber ?? string.Empty;
    }
}
