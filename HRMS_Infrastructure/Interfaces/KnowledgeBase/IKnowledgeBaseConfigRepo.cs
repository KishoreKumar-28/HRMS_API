using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.KnowledgeBase
{
    public interface IKnowledgeBaseConfigRepo
    {
        Task<long> CreateKnowledgeBaseConfigAsync(KnowledgeBaseConfig entity, CancellationToken ct);
        Task<List<int>> GetActiveKbIdsByCompanyIdAsync(Guid companyId, CancellationToken ct);
        Task<List<KnowledgeBaseConfigGridDto>> GetAllKnowledgeBaseConfigAsync(Guid? companyId = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        Task<KnowledgeBaseConfig?> GetByCompanyKbId(Guid companyId, int kbId, CancellationToken ct);
        Task<bool> GetByCompanyKbIdExists(Guid companyId, int kbId, CancellationToken ct);
        Task<KnowledgeBaseConfig?> GetByCompanyKbIdInActive(Guid companyId, int kbId, CancellationToken ct);
        Task UpdateKnowledgeBaseConfigAsync(KnowledgeBaseConfig entity, CancellationToken ct);
    }
}
