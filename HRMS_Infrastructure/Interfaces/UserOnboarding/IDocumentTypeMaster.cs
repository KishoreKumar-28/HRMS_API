using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserOnboarding
{
    public interface IDocumentTypeMaster
    {
        Task<int> CreateDocumentTypeMasterAsync(DocumentTypeMaster entity, CancellationToken ct = default);
        Task<IEnumerable<DocumentTypeMasterLoadDto>> GetAllDocumentTypeMastersAsync(string? type = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        Task<DocumentTypeMaster?> GetByNameAsync(string name, CancellationToken ct);
        Task<DocumentTypeMaster?> GetDocumentTypeMasterByIdAsync(int id, CancellationToken ct = default);
        IQueryable<DocumentTypeMaster> GetDocumentTypeMastersIdQueryable(int? id = null, string? type = null, CancellationToken ct = default);
        IQueryable<DocumentTypeMaster> GetDocumentTypeMastersQueryable(string? searchText = null, string? type = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        IQueryable<DocumentTypeMaster> GetDocumentTypeMastersTypeQueryable(string? type = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        Task UpdateDocumentTypeMasterAsync(DocumentTypeMaster entity, CancellationToken ct = default);
    }
}
