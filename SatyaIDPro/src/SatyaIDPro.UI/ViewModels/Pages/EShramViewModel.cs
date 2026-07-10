using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class EShramViewModel : DocumentBaseViewModel
{
    public override DocumentType DocumentType => DocumentType.EShramCard;
    public EShramViewModel(IDocumentDetectionService d, IImageProcessingService i, IPrintService p, PrintJobRepository j, CustomerRepository c, IAuthService a) : base(d, i, p, j, c, a) { }
    protected override void PopulateFields(DocumentExtractResult r) { base.PopulateFields(r); DocumentNumber = r.EShramNumber ?? string.Empty; }
}
