using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserOnboarding
{
    public interface IDocumentType
    {
        Task<int> CreateDocumentTypeAsync(DocumentType entity, CancellationToken ct = default);
        Task<IEnumerable<DocumentTypeLoadDto>> GetAllDocumentTypesAsync(int? masterId = null, string? type = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        Task<DocumentType?> GetByNameAndMasterAsync(string name, int masterId, CancellationToken ct);
        Task<DocumentType?> GetDocumentTypeByIdAsync(int id, CancellationToken ct = default);
        IQueryable<DocumentType> GetDocumentTypesQueryable(string? searchText = null, string? type = null, int? masterId = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        Task SoftDeleteDocumentTypeAsync(int id, int editedBy, string reason, CancellationToken ct = default);
        Task UpdateDocumentTypeAsync(DocumentType entity, CancellationToken ct = default);
    }
}