using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class HealthCardViewModel : DocumentBaseViewModel
{
    public override DocumentType DocumentType => DocumentType.HealthCard;
    public HealthCardViewModel(IDocumentDetectionService d, IImageProcessingService i, IPrintService p, PrintJobRepository j, CustomerRepository c, IAuthService a) : base(d, i, p, j, c, a) { }
}
