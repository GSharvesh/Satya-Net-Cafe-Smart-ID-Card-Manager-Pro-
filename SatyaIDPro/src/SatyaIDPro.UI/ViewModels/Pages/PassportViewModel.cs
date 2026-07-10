using SatyaIDPro.Application.DTOs;
using SatyaIDPro.Application.Interfaces;
using SatyaIDPro.Domain.Enums;
using SatyaIDPro.Infrastructure.Repositories;

namespace SatyaIDPro.UI.ViewModels.Pages;

public partial class PassportViewModel : DocumentBaseViewModel
{
    public override DocumentType DocumentType => DocumentType.Passport;
    public PassportViewModel(IDocumentDetectionService d, IImageProcessingService i, IPrintService p, PrintJobRepository j, CustomerRepository c, IAuthService a) : base(d, i, p, j, c, a) { }
    protected override void PopulateFields(DocumentExtractResult r) { base.PopulateFields(r); DocumentNumber = r.PassportNumber ?? string.Empty; }
}
