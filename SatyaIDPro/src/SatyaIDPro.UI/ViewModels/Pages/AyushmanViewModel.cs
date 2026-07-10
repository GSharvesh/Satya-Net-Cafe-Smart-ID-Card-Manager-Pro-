using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class AyushmanViewModel : DocumentBaseViewModel
{
    public override DocumentType DocumentType => DocumentType.AyushmanCard;
    public AyushmanViewModel(IDocumentDetectionService d, IImageProcessingService i, IPrintService p, PrintJobRepository j, CustomerRepository c, IAuthService a) : base(d, i, p, j, c, a) { }
}
