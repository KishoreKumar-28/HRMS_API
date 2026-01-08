using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.KnowledgeBase
{
    public interface IKnowledgeBaseDataRepo
    {
        Task<long> CreateKnowledgeBaseDataAsync(KnowledgeBaseDatum entity, CancellationToken ct);
        Task<List<int>> GetActiveKbConfigIdsByCompanyIdAsync(Guid companyId, CancellationToken ct);
        Task<List<KnowledgeBaseDataGridDto>> GetAllKnowledgeBaseDataAsync(Guid companyId, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        Task<KnowledgeBaseDatum?> GetByKbConfigId(int kbId, CancellationToken ct);
        Task UpdateKnowledgeBaseDataAsync(KnowledgeBaseDatum entity, CancellationToken ct);
    }
}
