using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.KnowledgeBase
{
    public interface IKnowledgeBaseRepo
    {
        Task<List<KnowledgeBaseMasterGridDto>> GetAllKnowledgeBaseMastersAsync(Guid companyId,string? searchText = null, int? parentId = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        Task<KnowledgeBaseMaster?> GetKnowledgeBaseMasterByIdAsync(int kbId, CancellationToken ct);
        Task<int> CreateKnowledgeBaseMasterAsync(KnowledgeBaseMaster entity, CancellationToken ct);
        Task UpdateKnowledgeBaseMasterAsync(KnowledgeBaseMaster entity,CancellationToken ct);
        Task<KnowledgeBaseMaster?> GetByNameAsync(string name, Guid companyId, CancellationToken ct);
    }
}
