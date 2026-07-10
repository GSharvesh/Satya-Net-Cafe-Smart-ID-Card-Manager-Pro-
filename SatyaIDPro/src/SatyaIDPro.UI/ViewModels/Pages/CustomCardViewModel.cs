using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class CustomCardViewModel : DocumentBaseViewModel
{
    public override DocumentType DocumentType => DocumentType.CustomPVC;

    [ObservableProperty] private string _cardTitle = "ID CARD";
    [ObservableProperty] private string _organisation = string.Empty;
    [ObservableProperty] private string _designation = string.Empty;
    [ObservableProperty] private string _idNumber = string.Empty;
    [ObservableProperty] private string _phone = string.Empty;
    [ObservableProperty] private string _bloodGroup = string.Empty;
    [ObservableProperty] private double _cardWidthMm = 85.725;
    [ObservableProperty] private double _cardHeightMm = 53.975;

    public CustomCardViewModel(
        IDocumentDetectionService detection,
        IImageProcessingService imaging,
        IPrintService printing,
        PrintJobRepository jobs,
        CustomerRepository customers,
        IAuthService auth)
        : base(detection, imaging, printing, jobs, customers, auth) { }

    [RelayCommand]
    private void ResetCardSize()
    {
        CardWidthMm = 85.725;
        CardHeightMm = 53.975;
    }
}
