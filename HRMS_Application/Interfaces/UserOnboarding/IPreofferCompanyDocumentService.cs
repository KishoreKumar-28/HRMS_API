using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    public interface IPreofferCompanyDocumentService
    {
        Task<bool> CreatePreofferCompanyDocumentAsync(PreofferCompanyDocumentCreateDto dto, CancellationToken ct);
        Task<bool> DeactivatePreofferCompanyDocumentAsync(long id, string reason, CancellationToken ct);
        Task<PreofferCompanyDocument> GetPreofferCompanyDocumentByIdAsync(long id, CancellationToken ct);
        Task<IEnumerable<PreofferCompanyDocument>> GetPreofferCompanyDocumentsByCompanyIdAsync(Guid companyId, CancellationToken ct);
      
        Task<IEnumerable<PreofferCompanyDocGetDto>> GetPreofferCompanyDocumentsWithMasterAsync(Guid companyId,string? type, CancellationToken ct);
        Task<bool> UpdatePreofferCompanyDocument(PreofferUpdateInDto dto, CancellationToken ct = default);
        Task<bool> UpdatePreofferCompanyDocumentAsync(PreofferCompanyDocumentUpdateDto dto, CancellationToken ct);
    }
}