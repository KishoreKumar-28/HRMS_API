using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserOnboarding
{
    public interface IPreofferCompanyDocument
    {
        Task<long> CreatePreofferCompanyDocumentAsync(PreofferCompanyDocument entity, CancellationToken ct);
        Task<bool> DeactivatePreofferCompanyDocumentAsync(long id, int userId, string? reason, CancellationToken ct);
        Task<bool> ExistsAsync(Guid companyId, int documentTypeId, CancellationToken ct);
        Task<PreofferCompanyDocument?> GetPreofferCompanyDocumentByIdAsync(long id, CancellationToken ct);
        Task<IEnumerable<PreofferCompanyDocument>> GetPreofferCompanyDocumentsByCompanyIdAsync(Guid companyId, CancellationToken ct);
        Task<bool> UpdatePreofferCompanyDocumentAsync(PreofferCompanyDocument entity, CancellationToken ct);
        Task<IEnumerable<PreofferCompanyDocumentListDto>> GetPreofferCompanyDocumentsWithMasterAsync(Guid companyId, CancellationToken ct);
        Task<bool> ExistsForCompanyExceptIdAsync(Guid companyId, int documentTypeId, long exceptId, CancellationToken ct);
    
        IQueryable<PreofferCompanyDocumentListDto> QueryPreofferCompanyDocumentsWithMaster(Guid companyId, int docTypeMasterId);
        Task<IEnumerable<PreofferCompanyDocument>> GetPreofferCompanyDocumentsByCompanyIdInActiveAsync(Guid companyId, CancellationToken ct);
        Task<PreofferCompanyDocument?> GetPreofferCompanyDocumentByDocIdAsync(long docId, Guid companyId, CancellationToken ct);
    }
}