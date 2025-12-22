using HRMS_Domain.Models.DTOs.KnowledgeBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.KnowledgeBase
{
    public interface IKnowledgeBaseConfigService
    {
        Task<bool> CreateAsync(KnowledgeConfigCreateDto dto, CancellationToken ct);
        Task<bool> DeleteAsync(KnowledgeConfigUpdateDto dto, CancellationToken ct);
        Task<List<KnowledgeBaseConfigGridDto>> GetAllKnowledgeBaseConfigAsync(Guid? companyId, bool? isActive, string? sortOrder, CancellationToken ct);
        Task<bool> UpdateAsync(KnowledgeConfigUpdateDto dto, CancellationToken ct);
    }
}
